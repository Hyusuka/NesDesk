namespace NexDesk.Domain.Procurement.Entities;

using NexDesk.Domain.Common;

public class GoodsReceiptItem : AuditableEntity
{
    public Guid GoodsReceiptId { get; set; }
    public GoodsReceipt GoodsReceipt { get; set; } = null!;

    public Guid PurchaseOrderItemId { get; set; }
    public PurchaseOrderItem PurchaseOrderItem { get; set; } = null!;

    public decimal QuantityReceived { get; set; }
}
