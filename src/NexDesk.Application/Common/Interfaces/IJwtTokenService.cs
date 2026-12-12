namespace NexDesk.Application.Common.Interfaces;

using NexDesk.Domain.Identity.Entities;

/// <summary>
/// Service for generating and validating JSON Web Tokens (JWT).
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> permissions);
    string GenerateRefreshToken();
    Guid? ValidateToken(string token);
}
