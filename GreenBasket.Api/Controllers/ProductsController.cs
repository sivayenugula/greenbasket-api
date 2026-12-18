using GreenBasket.Api.Data;
using GreenBasket.Api.DTOs;
using GreenBasket.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ShopDbContext db) : ControllerBase
{
    [HttpGet("count")]
    public async Task<IActionResult> Count() => Ok(await db.Products.CountAsync());

[HttpGet]
public async Task<IActionResult> GetAll(
    [FromQuery] string? search,
    [FromQuery] string? category)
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

    var products = await query
        .OrderBy(x => x.Name)
        .ToListAsync();

    return Ok(products);
}


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock() =>
        Ok(await db.Products.Where(x => x.IsActive && x.StockQuantity <= x.ReorderLevel)
            .OrderBy(x => x.StockQuantity).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        if (await db.Products.AnyAsync(x => x.Sku == request.Sku))
            return Conflict(new { message = "SKU already exists." });

        var product = new Product
        {
            Sku = request.Sku.Trim(),
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Unit = request.Unit.Trim(),
            UnitPrice = request.UnitPrice,
            StockQuantity = request.OpeningStock,
            ReorderLevel = request.ReorderLevel
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}/price")]
    public async Task<IActionResult> UpdatePrice(int id, UpdateProductPriceRequest request)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        product.UnitPrice = request.UnitPrice;
        await db.SaveChangesAsync();
        return Ok(product);
    }
}
