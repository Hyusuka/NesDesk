namespace NexDesk.Domain.Crm.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Enums;

/// <summary>
/// Represents an interaction (call, meeting, email) with a customer.
/// </summary>
public class CustomerInteraction : AuditableEntity
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public InteractionType Type { get; set; }
    public DateTime Date { get; set; }
    
    public string Notes { get; set; } = string.Empty;
    
    // Optional: link to HR employee who interacted (e.g. Sales Rep)
    public Guid? EmployeeId { get; set; }
}
