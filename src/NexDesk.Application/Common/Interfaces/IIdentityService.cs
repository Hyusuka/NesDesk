namespace NexDesk.Application.Common.Interfaces;

using NexDesk.Domain.Common;
using NexDesk.Domain.Identity.Entities;

/// <summary>
/// Abstraction for Identity operations (wraps UserManager/SignInManager).
/// </summary>
public interface IIdentityService
{
    Task<ApplicationUser?> GetUserByUsernameAsync(string username);
    Task<ApplicationUser?> GetUserByIdAsync(Guid userId);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
    Task<IList<string>> GetUserRolesAsync(ApplicationUser user);
    Task<IList<string>> GetUserPermissionsAsync(ApplicationUser user);
    Task<Result<Guid>> CreateUserAsync(string firstName, string lastName, string email, string username, string password);
    Task<Result> AddToRoleAsync(Guid userId, string role);
}
