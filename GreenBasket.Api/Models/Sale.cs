namespace GreenBasket.Api.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SoldAtUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public List<SaleItem> Items { get; set; } = [];
}
public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
