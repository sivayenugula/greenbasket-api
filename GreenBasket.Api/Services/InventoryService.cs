using GreenBasket.Api.Data;
using GreenBasket.Api.DTOs;
using GreenBasket.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Services;

public class InventoryService(ShopDbContext db) : IInventoryService
{
    public async Task<Purchase> CreatePurchaseAsync(CreatePurchaseRequest request)
    {
        if (!await db.Suppliers.AnyAsync(x => x.Id == request.SupplierId))
            throw new KeyNotFoundException("Supplier not found.");

        await using var transaction = await db.Database.BeginTransactionAsync();
        var purchase = new Purchase { SupplierId = request.SupplierId };

        foreach (var line in request.Items)
        {
            var product = await db.Products.FirstOrDefaultAsync(x => x.Id == line.ProductId && x.IsActive)
                ?? throw new KeyNotFoundException($"Product {line.ProductId} not found.");

            product.StockQuantity += line.Quantity;
            purchase.Items.Add(new PurchaseItem
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost
            });
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = "Purchase",
                QuantityChange = line.Quantity,
                Reference = "Purchase"
            });
        }

        purchase.TotalAmount = purchase.Items.Sum(x => x.Quantity * x.UnitCost);
        db.Purchases.Add(purchase);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return purchase;
    }

    public async Task<Sale> CreateSaleAsync(CreateSaleRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var sale = new Sale { PaymentMethod = request.PaymentMethod };

        foreach (var line in request.Items)
        {
            var product = await db.Products.FirstOrDefaultAsync(x => x.Id == line.ProductId && x.IsActive)
                ?? throw new KeyNotFoundException($"Product {line.ProductId} not found.");

            if (product.StockQuantity < line.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {product.Name}. Available: {product.StockQuantity}.");

            product.StockQuantity -= line.Quantity;
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = product.UnitPrice
            });
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = "Sale",
                QuantityChange = -line.Quantity,
                Reference = "Sale"
            });
        }

        sale.TotalAmount = sale.Items.Sum(x => x.Quantity * x.UnitPrice);
        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return sale;
    }
}
