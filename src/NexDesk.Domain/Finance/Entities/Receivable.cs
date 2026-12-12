namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Entities;
using NexDesk.Domain.Finance.Enums;

public class Receivable : AuditableEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime Date { get; set; }
    public DateTime? DueDate { get; set; }

    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }

    public ReceivableStatus Status { get; set; } = ReceivableStatus.Open;
}
