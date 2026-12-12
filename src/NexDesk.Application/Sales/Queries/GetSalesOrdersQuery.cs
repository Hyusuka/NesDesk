namespace NexDesk.Application.Sales.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Sales.Models;
using NexDesk.Domain.Common;

public record GetSalesOrdersQuery : IRequest<Result<List<SalesOrderDto>>>;

public class GetSalesOrdersQueryHandler : IRequestHandler<GetSalesOrdersQuery, Result<List<SalesOrderDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetSalesOrdersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<SalesOrderDto>>> Handle(GetSalesOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.SalesOrders
            .Include(so => so.Customer)
            .Include(so => so.Quotation)
            .Include(so => so.Items)
                .ThenInclude(i => i.Product)
            .AsNoTracking()
            .OrderByDescending(so => so.OrderDate)
            .Select(so => new SalesOrderDto
            {
                Id = so.Id,
                OrderNumber = so.OrderNumber,
                CustomerId = so.CustomerId,
                CustomerName = so.Customer.Name,
                QuotationId = so.QuotationId,
                QuotationNumber = so.Quotation != null ? so.Quotation.QuotationNumber : null,
                OrderDate = so.OrderDate,
                Status = so.Status,
                TotalAmount = so.TotalAmount,
                Notes = so.Notes,
                Items = so.Items.Select(i => new SalesOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Discount = i.Discount,
                    ShippedQuantity = i.ShippedQuantity
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return Result.Success(orders);
    }
}
