namespace NexDesk.Domain.Organization.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a structural/organizational unit within a branch (e.g., IT, HR).
/// </summary>
public class Department : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public Guid? ParentDepartmentId { get; set; }
    public Department? ParentDepartment { get; set; }

    public ICollection<Department> SubDepartments { get; set; } = new List<Department>();
    public ICollection<Position> Positions { get; set; } = new List<Position>();
}
