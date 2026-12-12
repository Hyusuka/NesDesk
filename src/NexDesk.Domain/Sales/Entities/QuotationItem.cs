namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Catalog.Entities;

public class QuotationItem : AuditableEntity
{
    public Guid QuotationId { get; set; }
    public Quotation Quotation { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}
