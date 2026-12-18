using GreenBasket.Api.Models;

namespace GreenBasket.Api.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(string? search, string? category);
}
