namespace NexDesk.Application.Catalog.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Catalog.Models;
using NexDesk.Domain.Common;

public record GetProductsQuery : IRequest<Result<List<ProductDto>>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<List<ProductDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.DefaultUnit)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                SKU = p.SKU,
                Barcode = p.Barcode,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                DefaultUnitId = p.DefaultUnitId,
                DefaultUnitName = p.DefaultUnit.Name,
                IsSerialNumberTracked = p.IsSerialNumberTracked,
                IsBatchTracked = p.IsBatchTracked,
                HasExpirationDate = p.HasExpirationDate
            })
            .ToListAsync(cancellationToken);

        return Result.Success(products);
    }
}
