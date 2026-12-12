namespace NexDesk.Domain.Helpdesk.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;

public class TicketHistory : AuditableEntity
{
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public Guid ChangedById { get; set; }
    public Employee ChangedBy { get; set; } = null!;

    public string FieldName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    public DateTime ChangedAt { get; set; }
}
