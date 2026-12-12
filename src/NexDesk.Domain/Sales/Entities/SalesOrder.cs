namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Entities;
using NexDesk.Domain.Sales.Enums;

public class SalesOrder : AuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public Guid? QuotationId { get; set; }
    public Quotation? Quotation { get; set; }

    public DateTime OrderDate { get; set; }
    
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;

    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }

    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
}
