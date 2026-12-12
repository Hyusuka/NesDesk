namespace NexDesk.Domain.HumanResources.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Enums;

/// <summary>
/// Configuration for a specific type of leave.
/// </summary>
public class LeaveTypeConfig : AuditableEntity
{
    public LeaveType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DefaultDaysPerYear { get; set; }
    public bool IsPaid { get; set; }
}
