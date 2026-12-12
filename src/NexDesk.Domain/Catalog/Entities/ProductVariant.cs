namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a specific variation of a product (e.g. Size L, Color Red).
/// </summary>
public class ProductVariant : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public string Name { get; set; } = string.Empty; // e.g. "Red - Large"
    
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    
    public decimal AdditionalCost { get; set; } // Price adjustment compared to base product
}
