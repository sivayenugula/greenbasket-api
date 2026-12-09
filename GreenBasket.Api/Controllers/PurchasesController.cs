using GreenBasket.Api.Data;
using GreenBasket.Api.DTOs;
using GreenBasket.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController(IInventoryService inventory, ShopDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Purchases.Include(x => x.Items).OrderByDescending(x => x.PurchasedAtUtc).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreatePurchaseRequest request)
    {
        var purchase = await inventory.CreatePurchaseAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = purchase.Id }, purchase);
    }
}
