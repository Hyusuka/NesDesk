namespace NexDesk.Application.Sales.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Sales.Entities;
using NexDesk.Domain.Sales.Enums;

public record CreateSalesOrderCommand : IRequest<Result<Guid>>
{
    public Guid CustomerId { get; set; }
    public Guid? QuotationId { get; set; }
    public string? Notes { get; set; }
    
    public List<CreateSalesOrderItemCommand> Items { get; set; } = new();
}

public record CreateSalesOrderItemCommand
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}

public class CreateSalesOrderCommandHandler : IRequestHandler<CreateSalesOrderCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateSalesOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateSalesOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items == null || !request.Items.Any())
            return Result.Failure<Guid>(new Error("SalesOrder.Validation", "Sales order must have at least one item."));

        string soNumber = $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

        var order = new SalesOrder
        {
            OrderNumber = soNumber,
            CustomerId = request.CustomerId,
            QuotationId = request.QuotationId,
            OrderDate = DateTime.UtcNow,
            Status = SalesOrderStatus.Draft,
            Notes = request.Notes,
            TotalAmount = request.Items.Sum(i => (i.Quantity * i.UnitPrice) - i.Discount)
        };

        foreach (var item in request.Items)
        {
            order.Items.Add(new SalesOrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Discount = item.Discount,
                ShippedQuantity = 0
            });
        }

        _context.SalesOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(order.Id);
    }
}
