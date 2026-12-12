namespace NexDesk.Application.Sales.Models;

using NexDesk.Domain.Sales.Enums;

public record SalesOrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    
    public Guid? QuotationId { get; set; }
    public string? QuotationNumber { get; set; }
    
    public DateTime OrderDate { get; set; }
    public SalesOrderStatus Status { get; set; }
    
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    
    public List<SalesOrderItemDto> Items { get; set; } = new();
}

public record SalesOrderItemDto
{
    public Guid Id { get; set; }
    
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal ShippedQuantity { get; set; }
}
