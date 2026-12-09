using GreenBasket.Api.Data;
using GreenBasket.Api.DTOs;
using GreenBasket.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController(IInventoryService inventory, ShopDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Sales.Include(x => x.Items).OrderByDescending(x => x.SoldAtUtc).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateSaleRequest request)
    {
        var sale = await inventory.CreateSaleAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = sale.Id }, sale);
    }
}
