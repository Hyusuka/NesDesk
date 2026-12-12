namespace NexDesk.Application.Inventory.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Inventory.Models;
using NexDesk.Domain.Common;

public record GetWarehousesQuery : IRequest<Result<List<WarehouseDto>>>;

public class GetWarehousesQueryHandler : IRequestHandler<GetWarehousesQuery, Result<List<WarehouseDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetWarehousesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<WarehouseDto>>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var warehouses = await _context.Warehouses
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseDto
            {
                Id = w.Id,
                Name = w.Name,
                Code = w.Code,
                Description = w.Description,
                Address = w.Address,
                IsActive = w.IsActive
            })
            .ToListAsync(cancellationToken);

        return Result.Success(warehouses);
    }
}
