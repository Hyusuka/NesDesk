namespace NexDesk.Domain.HumanResources.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents an employee's leave balance for a specific leave type and year.
/// </summary>
public class LeaveBalance : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid LeaveTypeConfigId { get; set; }
    public LeaveTypeConfig LeaveTypeConfig { get; set; } = null!;

    public int Year { get; set; }
    public decimal TotalDays { get; set; }
    public decimal UsedDays { get; set; }

    public decimal RemainingDays => TotalDays - UsedDays;
}
