using GreenBasket.Api.Models;

namespace GreenBasket.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ShopDbContext db)
    {
        if (db.Products.Any()) return;

        var supplier = new Supplier
        {
            Name = "Rythu Bazaar Wholesale",
            Phone = "9000000001",
            Address = "Hyderabad"
        };
        db.Suppliers.Add(supplier);

        db.Products.AddRange(
            new Product { Sku = "VEG-TOM-001", Name = "Tomato", Category = "Vegetable", Unit = "kg", UnitPrice = 30m, StockQuantity = 40, ReorderLevel = 10 },
            new Product { Sku = "VEG-POT-001", Name = "Potato", Category = "Vegetable", Unit = "kg", UnitPrice = 35m, StockQuantity = 50, ReorderLevel = 12 },
            new Product { Sku = "VEG-ONI-001", Name = "Onion", Category = "Vegetable", Unit = "kg", UnitPrice = 45m, StockQuantity = 35, ReorderLevel = 10 },
            new Product { Sku = "VEG-CHI-001", Name = "Green Chilli", Category = "Vegetable", Unit = "kg", UnitPrice = 60m, StockQuantity = 15, ReorderLevel = 5 },
            new Product { Sku = "VEG-CAR-001", Name = "Carrot", Category = "Vegetable", Unit = "kg", UnitPrice = 50m, StockQuantity = 20, ReorderLevel = 6 }
        );

        await db.SaveChangesAsync();
    }
}
