namespace GreenBasket.Api.Models;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string MovementType { get; set; } = ""; // Purchase, Sale, Adjustment
    public int QuantityChange { get; set; } // positive = stock in; negative = stock out
    public string Reference { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
