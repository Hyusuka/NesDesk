namespace NexDesk.Application.Common.Interfaces;

/// <summary>
/// Provides access to the current authenticated user's information.
/// </summary>
public interface ICurrentUser
{
    Guid? Id { get; }
    string? Email { get; }
    Guid? OrganizationId { get; }
    bool IsAuthenticated { get; }
}
