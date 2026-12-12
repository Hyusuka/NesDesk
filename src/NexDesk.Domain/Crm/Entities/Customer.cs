namespace NexDesk.Domain.Crm.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Enums;
using System.Collections.Generic;

/// <summary>
/// Represents a customer/client organization or individual.
/// </summary>
public class Customer : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
    public string? TaxNumber { get; set; }
    
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    
    public CustomerCategory Category { get; set; } = CustomerCategory.Corporate;
    
    public string? Notes { get; set; }

    // Navigation properties
    public ICollection<CustomerContact> Contacts { get; set; } = new List<CustomerContact>();
    public ICollection<CustomerAddress> Addresses { get; set; } = new List<CustomerAddress>();
    public ICollection<CustomerInteraction> Interactions { get; set; } = new List<CustomerInteraction>();
}
