namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;

public class WarehouseLocation : AuditableEntity
{
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    // Physical location details (optional)
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Bin { get; set; }
    
    public bool IsActive { get; set; } = true;
}
