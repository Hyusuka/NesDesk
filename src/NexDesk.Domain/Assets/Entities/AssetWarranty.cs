namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Assets.Enums;

public class AssetWarranty : AuditableEntity
{
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public string Provider { get; set; } = string.Empty;
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public string? Terms { get; set; }

    public WarrantyStatus Status { get; set; } = WarrantyStatus.Active;
}
