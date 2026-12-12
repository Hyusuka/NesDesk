namespace NexDesk.Application.Inventory.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Inventory.Models;
using NexDesk.Domain.Common;

public record GetInventoryLevelsQuery(Guid? WarehouseId = null, Guid? ProductId = null) : IRequest<Result<List<InventoryItemDto>>>;

public class GetInventoryLevelsQueryHandler : IRequestHandler<GetInventoryLevelsQuery, Result<List<InventoryItemDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetInventoryLevelsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<InventoryItemDto>>> Handle(GetInventoryLevelsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.InventoryItems
            .Include(i => i.WarehouseLocation)
                .ThenInclude(l => l.Warehouse)
            .Include(i => i.Product)
            .Include(i => i.ProductVariant)
            .AsNoTracking()
            .AsQueryable();
            
        if (request.WarehouseId.HasValue && request.WarehouseId != Guid.Empty)
        {
            query = query.Where(i => i.WarehouseLocation.WarehouseId == request.WarehouseId.Value);
        }
        
        if (request.ProductId.HasValue && request.ProductId != Guid.Empty)
        {
            query = query.Where(i => i.ProductId == request.ProductId.Value);
        }

        var items = await query
            .OrderBy(i => i.Product.Name)
            .Select(i => new InventoryItemDto
            {
                Id = i.Id,
                WarehouseLocationId = i.WarehouseLocationId,
                WarehouseLocationName = $"{i.WarehouseLocation.Warehouse.Name} - {i.WarehouseLocation.Name}",
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                ProductVariantId = i.ProductVariantId,
                ProductVariantName = i.ProductVariant != null ? i.ProductVariant.Name : null,
                SerialNumber = i.SerialNumber,
                BatchNumber = i.BatchNumber,
                ExpirationDate = i.ExpirationDate,
                QuantityOnHand = i.QuantityOnHand,
                QuantityReserved = i.QuantityReserved,
                QuantityAvailable = i.QuantityAvailable,
                AverageCost = i.AverageCost
            })
            .ToListAsync(cancellationToken);

        return Result.Success(items);
    }
}
