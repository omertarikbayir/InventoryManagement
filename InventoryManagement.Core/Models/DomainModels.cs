using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Core.Models;

/// <summary>
/// Core product entity with bilingual support and stock tracking.
/// Designed for extensibility in multi-tenant environments.
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    [RegularExpression(@"^[A-Za-z0-9]+$")]
    public string Barcode { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string NameTr { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string NameEn { get; set; } = string.Empty;
    
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; }
    
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class Supplier
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    public string? ContactInfo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public string MovementType { get; set; } = "IN"; // IN/OUT
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}
