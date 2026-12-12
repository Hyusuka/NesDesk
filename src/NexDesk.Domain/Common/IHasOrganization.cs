namespace NexDesk.Domain.Common;

/// <summary>
/// Interface for entities that belong to a specific organization (multi-tenancy).
/// </summary>
public interface IHasOrganization
{
    /// <summary>
    /// Gets or sets the identifier of the organization this entity belongs to.
    /// </summary>
    Guid OrganizationId { get; set; }
}
