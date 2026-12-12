namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Catalog.Entities;

public class InventoryItem : AuditableEntity
{
    // The physical location of this stock
    public Guid WarehouseLocationId { get; set; }
    public WarehouseLocation WarehouseLocation { get; set; } = null!;
    
    // The product being stocked
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public Guid? ProductVariantId { get; set; }
    public ProductVariant? ProductVariant { get; set; }
    
    // Tracking specific instances (optional)
    public string? SerialNumber { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpirationDate { get; set; }
    
    // Quantities
    public decimal QuantityOnHand { get; set; }
    public decimal QuantityReserved { get; set; } // Reserved for sales orders/transfers
    public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    
    // Simple Valuation
    public decimal AverageCost { get; set; }
}
