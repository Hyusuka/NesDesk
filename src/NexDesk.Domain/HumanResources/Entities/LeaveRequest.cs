namespace NexDesk.Domain.HumanResources.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Enums;

/// <summary>
/// Represents a leave request submitted by an employee.
/// </summary>
public class LeaveRequest : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid LeaveTypeConfigId { get; set; }
    public LeaveTypeConfig LeaveTypeConfig { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public decimal RequestedDays { get; set; }
    
    public string Reason { get; set; } = string.Empty;
    
    public LeaveStatus Status { get; set; } = LeaveStatus.Draft;
    
    // Approval tracking (simplified for now, full workflow engine in Phase M)
    public Guid? ManagerApprovalById { get; set; }
    public DateTime? ManagerApprovalDate { get; set; }
    
    public Guid? HrApprovalById { get; set; }
    public DateTime? HrApprovalDate { get; set; }
}
