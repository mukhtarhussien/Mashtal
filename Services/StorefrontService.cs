using mashtalweb.Data;
using mashtalweb.Models;
using Microsoft.EntityFrameworkCore;

namespace mashtalweb.Services;

public sealed class StorefrontService(StoreDbContext? db = null)
{
    public bool IsConfigured => db is not null;

    public async Task<List<Product>> GetCatalogAsync(string scope, string? type, string? search, CancellationToken cancellationToken = default)
    {
        if (db is null)
            return [];

        var query = db.Products.AsNoTracking().Where(product => product.IsVisible);
        if (scope == "natural")
        {
            query = query.Where(product => product.Category != "plant");
            var category = type switch
            {
                "honey" => "honey",
                "vinegar" => "vinegar",
                "oils" or "oil" => "oil",
                _ => null
            };
            if (category is not null)
                query = query.Where(product => product.Category == category);
        }
        else
        {
            query = query.Where(product => product.Category == "plant");
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var escapedSearch = search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            query = query.Where(product => EF.Functions.ILike(product.Name, $"%{escapedSearch}%"));
        }

        return await query.OrderBy(product => product.Name).ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetProductAsync(long id, CancellationToken cancellationToken = default)
    {
        return db is null
            ? null
            : await db.Products.AsNoTracking().FirstOrDefaultAsync(product => product.Id == id && product.IsVisible, cancellationToken);
    }

    public async Task<List<Product>> GetProductsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        if (db is null)
            return [];
        var productIds = ids.Distinct().ToArray();
        return await db.Products.AsNoTracking()
            .Where(product => productIds.Contains(product.Id) && product.IsVisible && product.IsAvailable)
            .ToListAsync(cancellationToken);
    }

    public async Task<BuyRequest> CreateBuyRequestAsync(
        string customerName,
        string customerPhone,
        IReadOnlyDictionary<long, int> cart,
        CancellationToken cancellationToken = default)
    {
        if (db is null)
            throw new InvalidOperationException("Neon database is not configured.");
        if (cart.Count == 0 || cart.Any(line => line.Value is < 1 or > 20))
            throw new OrderValidationException("Cart is empty or has an invalid quantity.");

        var products = await db.Products
            .Where(product => cart.Keys.Contains(product.Id) && product.IsVisible && product.IsAvailable)
            .ToDictionaryAsync(product => product.Id, cancellationToken);
        if (products.Count != cart.Count)
            throw new OrderValidationException("One or more products are no longer available.");

        var request = new BuyRequest
        {
            CustomerName = customerName.Trim(),
            CustomerPhone = customerPhone.Trim(),
            Status = "pending",
            CreatedAt = DateTimeOffset.UtcNow
        };

        foreach (var (productId, quantity) in cart)
        {
            var product = products[productId];
            var lineTotal = product.Price * quantity;
            request.Total += lineTotal;
            request.Items.Add(new BuyRequestItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.Price,
                LineTotal = lineTotal
            });
        }

        db.BuyRequests.Add(request);
        await db.SaveChangesAsync(cancellationToken);
        return request;
    }
}
