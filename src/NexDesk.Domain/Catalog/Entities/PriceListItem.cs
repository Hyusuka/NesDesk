namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents the price for a specific product/variant on a price list.
/// </summary>
public class PriceListItem : AuditableEntity
{
    public Guid PriceListId { get; set; }
    public PriceList PriceList { get; set; } = null!;
    
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public Guid? ProductVariantId { get; set; }
    public ProductVariant? ProductVariant { get; set; }
    
    public decimal Price { get; set; }
}
