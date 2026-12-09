using System.ComponentModel.DataAnnotations;

namespace GreenBasket.Api.DTOs;

public record CreateSupplierRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(20)] string Phone,
    [StringLength(200)] string Address);

public record PurchaseLineRequest(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 100000)] int Quantity,
    [Range(0.01, 1000000)] decimal UnitCost);

public record CreatePurchaseRequest(
    [Range(1, int.MaxValue)] int SupplierId,
    [Required, MinLength(1)] List<PurchaseLineRequest> Items);

public record SaleLineRequest(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 100000)] int Quantity);

public record CreateSaleRequest(
    [Required, MinLength(1)] List<SaleLineRequest> Items,
    [Required, StringLength(20)] string PaymentMethod);
