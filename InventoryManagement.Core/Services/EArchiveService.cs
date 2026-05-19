using InventoryManagement.Core.Models;
using System;
using System.Threading.Tasks;

namespace InventoryManagement.Core.Services;

/// <summary>
/// Stub implementation for Turkish e-archive (e-fatura) invoicing integration.
/// Designed to be replaced with real Gelir İdaresi API calls.
/// </summary>
public class EArchiveService
{
    public async Task<string> CreateInvoiceAsync(Product product, int quantity)
    {
        // Mock Turkish e-archive payload
        await Task.Delay(200);
        return $"EARCHIVE-{DateTime.UtcNow:yyyyMMddHHmmss}-{product.Barcode}";
    }
}
