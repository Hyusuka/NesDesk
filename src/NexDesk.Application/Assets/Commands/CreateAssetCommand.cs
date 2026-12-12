namespace NexDesk.Application.Assets.Commands;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Assets.Entities;
using NexDesk.Domain.Assets.Enums;

public record CreateAssetCommand : IRequest<Result<Guid>>
{
    public string AssetTag { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public string? LocationId { get; set; }
}

public class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateAssetCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        var categoryExists = await _context.AssetCategories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure<Guid>(new Error("Asset.CategoryNotFound", "The specified asset category does not exist."));
        }

        var tagExists = await _context.Assets.AnyAsync(a => a.AssetTag == request.AssetTag, cancellationToken);
        if (tagExists)
        {
            return Result.Failure<Guid>(new Error("Asset.TagExists", "An asset with the same Asset Tag already exists."));
        }

        var asset = new Asset
        {
            AssetTag = request.AssetTag,
            SerialNumber = request.SerialNumber,
            Name = request.Name,
            CategoryId = request.CategoryId,
            PurchaseDate = request.PurchaseDate,
            PurchasePrice = request.PurchasePrice,
            LocationId = request.LocationId,
            Status = AssetStatus.InStock // Defaulting to InStock assuming procurement is complete
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(asset.Id);
    }
}
