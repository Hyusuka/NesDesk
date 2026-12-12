namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Procurement.Entities;
using NexDesk.Domain.Finance.Enums;

public class Payable : AuditableEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public DateTime Date { get; set; }
    public DateTime? DueDate { get; set; }

    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }

    public PayableStatus Status { get; set; } = PayableStatus.Open;
}
