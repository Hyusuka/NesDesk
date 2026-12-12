namespace NexDesk.Domain.Identity.Entities;

using Microsoft.AspNetCore.Identity;
using NexDesk.Domain.Common;

/// <summary>
/// Represents a role in the application. Extends IdentityRole for ASP.NET Core Identity integration.
/// </summary>
public class ApplicationRole : IdentityRole<Guid>, ISoftDeletable
{
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRole { get; set; } // If true, cannot be deleted
    
    // Audit fields
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }

    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
