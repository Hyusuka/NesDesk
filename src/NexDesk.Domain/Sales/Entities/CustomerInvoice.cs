namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Entities;
using NexDesk.Domain.Sales.Enums;

public class CustomerInvoice : AuditableEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public Guid? SalesOrderId { get; set; }
    public SalesOrder? SalesOrder { get; set; }

    public DateTime IssueDate { get; set; }
    public DateTime? DueDate { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
}
