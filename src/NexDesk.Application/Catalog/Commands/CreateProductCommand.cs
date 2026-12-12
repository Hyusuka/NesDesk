namespace NexDesk.Application.Catalog.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Catalog.Entities;
using NexDesk.Domain.Common;

public record CreateProductCommand : IRequest<Result<Guid>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public Guid CategoryId { get; set; }
    public Guid DefaultUnitId { get; set; }
    public bool IsSerialNumberTracked { get; set; }
    public bool IsBatchTracked { get; set; }
    public bool HasExpirationDate { get; set; }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<Guid>(new Error("Product.Validation", "Product name is required."));
        }
        
        if (request.CategoryId == Guid.Empty)
        {
            return Result.Failure<Guid>(new Error("Product.Validation", "Product category is required."));
        }
        
        if (request.DefaultUnitId == Guid.Empty)
        {
            return Result.Failure<Guid>(new Error("Product.Validation", "Default unit of measure is required."));
        }

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            SKU = request.SKU,
            Barcode = request.Barcode,
            CategoryId = request.CategoryId,
            DefaultUnitId = request.DefaultUnitId,
            IsSerialNumberTracked = request.IsSerialNumberTracked,
            IsBatchTracked = request.IsBatchTracked,
            HasExpirationDate = request.HasExpirationDate,
            IsActive = true
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(product.Id);
    }
}
