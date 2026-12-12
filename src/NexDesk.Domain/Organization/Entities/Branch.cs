namespace NexDesk.Domain.Organization.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a branch or physical/logical location of a company.
/// </summary>
public class Branch : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}
