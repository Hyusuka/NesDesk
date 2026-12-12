namespace NexDesk.Domain.Crm.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a physical address for a customer.
/// </summary>
public class CustomerAddress : AuditableEntity
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    public bool IsPrimary { get; set; }
    public string AddressType { get; set; } = "Billing"; // e.g., Billing, Shipping, HQ
}
