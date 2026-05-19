using InventoryManagement.Core.Data;
using InventoryManagement.Core.Models;
using InventoryManagement.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InventoryManagement.Tests;

public class RepositoryTests
{
    [Fact]
    public async Task AddProduct_ShouldPersist()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;

        await using var context = new InventoryDbContext(options);
        var repo = new Repository<Product>(context);

        var product = new Product { Barcode = "TEST001", NameTr = "Test", NameEn = "Test" };
        await repo.AddAsync(product);

        Assert.Single(await repo.GetAllAsync());
    }

    [Fact]
    public async Task GetById_ShouldReturnCorrectEntity()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase("TestDb2")
            .Options;

        await using var context = new InventoryDbContext(options);
        var repo = new Repository<Product>(context);
        var product = new Product { Id = 42, Barcode = "BAR42", NameTr = "Test", NameEn = "Test" };
        await repo.AddAsync(product);

        var fetched = await repo.GetByIdAsync(42);
        Assert.Equal("BAR42", fetched?.Barcode);
    }

    [Fact]
    public async Task Delete_ShouldRemoveEntity()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase("TestDb3")
            .Options;

        await using var context = new InventoryDbContext(options);
        var repo = new Repository<Supplier>(context);
        var supplier = new Supplier { Id = 1, Name = "Test Supplier" };
        await repo.AddAsync(supplier);

        await repo.DeleteAsync(1);
        var remaining = await repo.GetAllAsync();
        Assert.Empty(remaining);
    }
}
