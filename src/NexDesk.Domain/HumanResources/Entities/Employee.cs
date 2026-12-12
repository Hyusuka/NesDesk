namespace NexDesk.Domain.HumanResources.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Enums;
using NexDesk.Domain.Organization.Entities;

/// <summary>
/// Represents an employee in the system.
/// </summary>
public class Employee : AuditableEntity
{
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }

    public EmploymentStatus Status { get; set; } = EmploymentStatus.FullTime;

    // Foreign Keys to Organization Module
    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? PositionId { get; set; }
    public Position? Position { get; set; }

    // Optional link to Identity (Login Account)
    public Guid? UserId { get; set; }
}
