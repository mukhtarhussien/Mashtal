namespace mashtalweb.Models;

public sealed class Product
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "plant";
    public string ImageUrl { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
    public bool IsVisible { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
}
