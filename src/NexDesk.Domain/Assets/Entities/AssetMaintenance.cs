namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Assets.Enums;

public class AssetMaintenance : AuditableEntity
{
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    public string? Provider { get; set; }
    public decimal Cost { get; set; }
    
    public string? Description { get; set; }

    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Scheduled;
}
