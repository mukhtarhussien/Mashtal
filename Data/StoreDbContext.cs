using mashtalweb.Models;
using Microsoft.EntityFrameworkCore;

namespace mashtalweb.Data;

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<BuyRequest> BuyRequests => Set<BuyRequest>();
    public DbSet<BuyRequestItem> BuyRequestItems => Set<BuyRequestItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("product");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Id).HasColumnName("id");
            entity.Property(product => product.Name).HasColumnName("name").HasMaxLength(180).IsRequired();
            entity.Property(product => product.Category).HasColumnName("category").HasMaxLength(32).IsRequired();
            entity.Property(product => product.ImageUrl).HasColumnName("image_url").HasMaxLength(500).IsRequired();
            entity.Property(product => product.Price).HasColumnName("price").HasPrecision(12, 2);
            entity.Property(product => product.Description).HasColumnName("description").IsRequired();
            entity.Property(product => product.IsAvailable).HasColumnName("is_available");
            entity.Property(product => product.IsVisible).HasColumnName("is_visible");
            entity.Property(product => product.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.HasIndex(product => new { product.Category, product.IsVisible }).HasDatabaseName("ix_product_category_visible");
        });

        modelBuilder.Entity<BuyRequest>(entity =>
        {
            entity.ToTable("buy_request");
            entity.HasKey(request => request.Id);
            entity.Property(request => request.Id).HasColumnName("id");
            entity.Property(request => request.CustomerName).HasColumnName("customer_name").HasMaxLength(160).IsRequired();
            entity.Property(request => request.CustomerPhone).HasColumnName("customer_phone").HasMaxLength(32).IsRequired();
            entity.Property(request => request.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
            entity.Property(request => request.Total).HasColumnName("total").HasPrecision(12, 2);
            entity.Property(request => request.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.HasIndex(request => request.CreatedAt).HasDatabaseName("ix_buy_request_created_at");
            entity.HasMany(request => request.Items).WithOne(item => item.BuyRequest)
                .HasForeignKey(item => item.BuyRequestId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BuyRequestItem>(entity =>
        {
            entity.ToTable("buy_request_item");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.BuyRequestId).HasColumnName("buy_request_id");
            entity.Property(item => item.ProductId).HasColumnName("product_id");
            entity.Property(item => item.ProductName).HasColumnName("product_name").HasMaxLength(180).IsRequired();
            entity.Property(item => item.Quantity).HasColumnName("quantity");
            entity.Property(item => item.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2);
            entity.Property(item => item.LineTotal).HasColumnName("line_total").HasPrecision(12, 2);
            entity.HasOne(item => item.Product).WithMany().HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
