namespace NexDesk.Domain.Organization.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a job position/role within a department (e.g., Software Engineer, HR Manager).
/// </summary>
public class Position : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsManagerial { get; set; }

    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
}
