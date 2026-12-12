namespace mashtalweb.Models;

public sealed class BuyRequest
{
    public long Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public string Status { get; set; } = "pending";
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<BuyRequestItem> Items { get; set; } = [];
}

public sealed class BuyRequestItem
{
    public long Id { get; set; }
    public long BuyRequestId { get; set; }
    public BuyRequest BuyRequest { get; set; } = null!;
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
