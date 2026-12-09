using GreenBasket.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenBasket.Api.Data;

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasIndex(x => x.Sku).IsUnique();
        modelBuilder.Entity<Product>().Property(x => x.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<Purchase>().Property(x => x.TotalAmount).HasPrecision(12, 2);
        modelBuilder.Entity<Sale>().Property(x => x.TotalAmount).HasPrecision(12, 2);
        modelBuilder.Entity<PurchaseItem>().Property(x => x.UnitCost).HasPrecision(10, 2);
        modelBuilder.Entity<SaleItem>().Property(x => x.UnitPrice).HasPrecision(10, 2);

        modelBuilder.Entity<Purchase>()
            .HasMany(x => x.Items).WithOne(x => x.Purchase)
            .HasForeignKey(x => x.PurchaseId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Sale>()
            .HasMany(x => x.Items).WithOne(x => x.Sale)
            .HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Cascade);
    }
}
