namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Entities;
using NexDesk.Domain.Sales.Enums;

public class Quotation : AuditableEntity
{
    public string QuotationNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime QuotationDate { get; set; }
    public DateTime? ExpiryDate { get; set; }

    public QuotationStatus Status { get; set; } = QuotationStatus.Draft;

    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }

    public ICollection<QuotationItem> Items { get; set; } = new List<QuotationItem>();
}
