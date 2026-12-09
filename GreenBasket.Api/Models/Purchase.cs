namespace GreenBasket.Api.Models;

public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public DateTime PurchasedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public List<PurchaseItem> Items { get; set; } = [];
}
public class PurchaseItem
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
