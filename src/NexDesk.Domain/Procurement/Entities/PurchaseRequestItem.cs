namespace NexDesk.Domain.Procurement.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Catalog.Entities;

public class PurchaseRequestItem : AuditableEntity
{
    public Guid PurchaseRequestId { get; set; }
    public PurchaseRequest PurchaseRequest { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    public string? Notes { get; set; }
}
