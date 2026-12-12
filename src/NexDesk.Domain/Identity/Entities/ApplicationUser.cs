namespace NexDesk.Domain.Identity.Entities;

using Microsoft.AspNetCore.Identity;
using NexDesk.Domain.Common;

/// <summary>
/// Represents a user in the application. Extends IdentityUser for ASP.NET Core Identity integration.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>, ISoftDeletable
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    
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
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
