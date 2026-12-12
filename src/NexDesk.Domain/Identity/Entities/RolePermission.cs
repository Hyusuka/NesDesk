namespace NexDesk.Domain.Identity.Entities;

/// <summary>
/// Join entity between ApplicationRole and Permission.
/// </summary>
public class RolePermission
{
    public Guid RoleId { get; set; }
    public ApplicationRole Role { get; set; } = null!;

    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}
