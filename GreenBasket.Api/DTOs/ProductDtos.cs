using System.ComponentModel.DataAnnotations;

namespace GreenBasket.Api.DTOs;

public record CreateProductRequest(
    [Required, StringLength(30)] string Sku,
    [Required, StringLength(100)] string Name,
    [Required, StringLength(50)] string Category,
    [Required, StringLength(10)] string Unit,
    [Range(0.01, 1000000)] decimal UnitPrice,
    [Range(0, 1000000)] int OpeningStock,
    [Range(0, 1000000)] int ReorderLevel);

public record UpdateProductPriceRequest([Range(0.01, 1000000)] decimal UnitPrice);
