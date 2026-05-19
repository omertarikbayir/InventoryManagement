using InventoryManagement.Core.Models;
using InventoryManagement.Core.Services;
using Xunit;

namespace InventoryManagement.Tests;

public class ExportServiceTests
{
    [Fact]
    public void ExportToExcel_ShouldCreateFile()
    {
        var service = new ExportService();
        var products = new[] { new Product { Barcode = "123", NameTr = "Test", NameEn = "Test", StockQuantity = 10 } };
        var path = Path.Combine(Path.GetTempPath(), "test_export.xlsx");

        service.ExportToExcel(products, path);

        Assert.True(File.Exists(path));
        File.Delete(path);
    }
}
