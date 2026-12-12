namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;

public class StockTransfer : AuditableEntity
{
    public Guid FromWarehouseId { get; set; }
    public Warehouse FromWarehouse { get; set; } = null!;
    
    public Guid ToWarehouseId { get; set; }
    public Warehouse ToWarehouse { get; set; } = null!;
    
    public DateTime TransferDate { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending, InTransit, Received, Cancelled
    
    public string? Reference { get; set; }
}
