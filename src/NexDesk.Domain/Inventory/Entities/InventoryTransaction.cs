namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Inventory.Enums;

public class InventoryTransaction : AuditableEntity
{
    public Guid InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = null!;
    
    public TransactionType Type { get; set; }
    
    // Positive for receipt/transfer-in, negative for issue/transfer-out
    public decimal Quantity { get; set; }
    
    public DateTime TransactionDate { get; set; }
    
    // E.g., PO-1234, SO-5678, Transfer-90
    public string? ReferenceNumber { get; set; }
    
    public string? Notes { get; set; }
}
