namespace NexDesk.Domain.Procurement.Entities;

using NexDesk.Domain.Common;

public class SupplierInvoice : AuditableEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public Guid? PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }

    public DateTime InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }

    public decimal TotalAmount { get; set; }
    public bool IsPaid { get; set; }
}
