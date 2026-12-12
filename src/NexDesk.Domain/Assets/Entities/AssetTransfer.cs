namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;
using NexDesk.Domain.Assets.Enums;

public class AssetTransfer : AuditableEntity
{
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public Guid FromEmployeeId { get; set; }
    public Employee FromEmployee { get; set; } = null!;

    public Guid ToEmployeeId { get; set; }
    public Employee ToEmployee { get; set; } = null!;

    public DateTime TransferDate { get; set; }
    
    public string? Reason { get; set; }
    
    public AssetTransferStatus Status { get; set; } = AssetTransferStatus.Pending;
}
