namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;
using System.Collections.Generic;

/// <summary>
/// Represents a base product in the catalog.
/// </summary>
public class Product : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Tracking Flags for Inventory
    public bool IsSerialNumberTracked { get; set; }
    public bool IsBatchTracked { get; set; }
    public bool HasExpirationDate { get; set; }

    // Foreign Keys
    public Guid CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;
    
    public Guid DefaultUnitId { get; set; }
    public UnitOfMeasure DefaultUnit { get; set; } = null!;
    
    // Navigation Properties
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}
