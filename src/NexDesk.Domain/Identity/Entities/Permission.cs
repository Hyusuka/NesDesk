namespace NexDesk.Domain.Identity.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a specific permission (e.g., ticket.read) in the application.
/// </summary>
public class Permission : BaseEntity
{
    public string SystemName { get; set; } = string.Empty; // e.g., ticket.read
    public string Module { get; set; } = string.Empty;     // e.g., ITSM
    public string Action { get; set; } = string.Empty;     // e.g., Read
    public string Description { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
