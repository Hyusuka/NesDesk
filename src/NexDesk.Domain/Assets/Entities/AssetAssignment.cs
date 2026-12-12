namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;

public class AssetAssignment : AuditableEntity
{
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime AssignedDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public string? ConditionOut { get; set; }
    public string? ConditionIn { get; set; }
    
    public string? Notes { get; set; }
}
