namespace NexDesk.Domain.Helpdesk.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;

public class TicketComment : AuditableEntity
{
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public Guid AuthorId { get; set; }
    public Employee Author { get; set; } = null!;

    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; } = false;
}
