using GreenBasket.Api.Data;
using GreenBasket.Api.DTOs;
using GreenBasket.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController(ShopDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Suppliers.OrderBy(x => x.Name).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateSupplierRequest request)
    {
        var supplier = new Supplier
        {
            Name = request.Name.Trim(),
            Phone = request.Phone.Trim(),
            Address = request.Address?.Trim() ?? ""
        };
        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = supplier.Id }, supplier);
    }
}
