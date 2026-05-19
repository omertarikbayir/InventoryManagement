using Microsoft.EntityFrameworkCore;
using InventoryManagement.Core.Models;

namespace InventoryManagement.Core.Data;

/// <summary>
/// Central EF Core context. Configured for bilingual domain and optimized queries.
/// </summary>
public class InventoryDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Supplier)
            .WithMany()
            .HasForeignKey(p => p.SupplierId);
    }
}
