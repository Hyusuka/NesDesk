namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Catalog.Entities;

public class SalesOrderItem : AuditableEntity
{
    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal ShippedQuantity { get; set; }
}
