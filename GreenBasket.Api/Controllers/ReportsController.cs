using GreenBasket.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(ShopDbContext db) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var today = DateTime.UtcNow.Date;
        var sales = await db.Sales.Where(x => x.SoldAtUtc >= today).ToListAsync();
        return Ok(new
        {
            dateUtc = today,
            totalProducts = await db.Products.CountAsync(x => x.IsActive),
            totalSuppliers = await db.Suppliers.CountAsync(),
            lowStockProducts = await db.Products.CountAsync(x => x.IsActive && x.StockQuantity <= x.ReorderLevel),
            todaySalesCount = sales.Count,
            todaySalesAmount = sales.Sum(x => x.TotalAmount)
        });
    }

    [HttpGet("stock-movements")]
    public async Task<IActionResult> StockMovements() =>
        Ok(await db.StockMovements.OrderByDescending(x => x.CreatedAtUtc).Take(100).ToListAsync());
}
