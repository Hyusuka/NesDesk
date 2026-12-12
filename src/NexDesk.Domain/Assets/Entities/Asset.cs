namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Assets.Enums;

public class Asset : AuditableEntity
{
    public string AssetTag { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    public Guid CategoryId { get; set; }
    public AssetCategory Category { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Procured;

    public string? LocationId { get; set; } // Could link to a specific Location entity later
}
