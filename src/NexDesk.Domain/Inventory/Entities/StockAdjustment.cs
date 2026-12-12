namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Inventory.Enums;

public class StockAdjustment : AuditableEntity
{
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public DateTime AdjustmentDate { get; set; }
    
    public AdjustmentReason Reason { get; set; }
    
    public string Status { get; set; } = "Draft"; // Draft, Approved, Completed, Cancelled
    
    public string? Notes { get; set; }
}
