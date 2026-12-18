using GreenBasket.Api.Data;
using GreenBasket.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Services;

public class ProductService(ShopDbContext db) : IProductService
{
    public async Task<List<Product>> GetProductsAsync(
        string? search,
        string? category)
    {
        var query = db.Products.AsNoTracking();

        // Filter by product name
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim().ToLower();

            query = query.Where(x =>
                x.Name.ToLower().Contains(searchTerm));
        }

        // Filter by product category
        if (!string.IsNullOrWhiteSpace(category))
        {
            var categoryTerm = category.Trim().ToLower();

            query = query.Where(x =>
                x.Category.ToLower() == categoryTerm);
        }

        return await query
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}
