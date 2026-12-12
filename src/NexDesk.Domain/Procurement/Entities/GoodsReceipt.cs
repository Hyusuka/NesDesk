namespace NexDesk.Domain.Procurement.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Inventory.Entities;
using NexDesk.Domain.Procurement.Enums;

public class GoodsReceipt : AuditableEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;

    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public DateTime ReceiptDate { get; set; }

    public GoodsReceiptStatus Status { get; set; } = GoodsReceiptStatus.Draft;

    public string? Notes { get; set; }

    public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();
}
