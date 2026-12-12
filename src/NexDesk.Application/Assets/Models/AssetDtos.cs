namespace NexDesk.Application.Assets.Models;

using NexDesk.Domain.Assets.Enums;

public record AssetDto
{
    public Guid Id { get; set; }
    public string AssetTag { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public AssetStatus Status { get; set; }
    public string? LocationId { get; set; }
}

public record AssetCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal DepreciationRate { get; set; }
    public bool IsActive { get; set; }
}
