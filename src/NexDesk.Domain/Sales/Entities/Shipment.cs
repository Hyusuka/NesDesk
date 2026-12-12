namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;

public class Shipment : AuditableEntity
{
    public string ShipmentNumber { get; set; } = string.Empty;

    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;

    public DateTime ShipmentDate { get; set; }
    
    public string? Carrier { get; set; }
    public string? TrackingNumber { get; set; }
    
    // Status can be simple string or enum (Pending, Shipped, Delivered)
    public string Status { get; set; } = "Pending";
}
