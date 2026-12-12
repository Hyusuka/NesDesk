namespace NexDesk.Application.Assets.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Assets.Models;
using NexDesk.Domain.Common;

public record GetAssetsQuery : IRequest<Result<List<AssetDto>>>;

public class GetAssetsQueryHandler : IRequestHandler<GetAssetsQuery, Result<List<AssetDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAssetsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AssetDto>>> Handle(GetAssetsQuery request, CancellationToken cancellationToken)
    {
        var assets = await _context.Assets
            .Include(a => a.Category)
            .AsNoTracking()
            .OrderByDescending(a => a.PurchaseDate)
            .Select(a => new AssetDto
            {
                Id = a.Id,
                AssetTag = a.AssetTag,
                SerialNumber = a.SerialNumber,
                Name = a.Name,
                CategoryId = a.CategoryId,
                CategoryName = a.Category.Name,
                PurchaseDate = a.PurchaseDate,
                PurchasePrice = a.PurchasePrice,
                Status = a.Status,
                LocationId = a.LocationId
            })
            .ToListAsync(cancellationToken);

        return Result.Success(assets);
    }
}
