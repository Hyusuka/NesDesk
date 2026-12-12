namespace NexDesk.Domain.Procurement.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Procurement.Enums;

public class PurchaseRequest : AuditableEntity
{
    public string RequestNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid RequestedById { get; set; }
    public PurchaseRequestStatus Status { get; set; } = PurchaseRequestStatus.Draft;
    public string? Notes { get; set; }

    public ICollection<PurchaseRequestItem> Items { get; set; } = new List<PurchaseRequestItem>();
}
