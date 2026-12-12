namespace NexDesk.Domain.Crm.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a contact person at a customer organization.
/// </summary>
public class CustomerContact : AuditableEntity
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    
    public string? JobTitle { get; set; }
    
    public bool IsPrimary { get; set; }
}
