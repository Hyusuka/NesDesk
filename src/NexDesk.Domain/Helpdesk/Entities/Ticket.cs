namespace NexDesk.Domain.Helpdesk.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Enums;
using NexDesk.Domain.HumanResources.Entities;
using NexDesk.Domain.Assets.Entities;

public class Ticket : AuditableEntity
{
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketCategory Category { get; set; } = TicketCategory.Software;

    public Guid ReporterId { get; set; }
    public Employee Reporter { get; set; } = null!;

    public Guid? AssigneeId { get; set; }
    public Employee? Assignee { get; set; }

    public Guid? AssetId { get; set; }
    public Asset? Asset { get; set; }

    public DateTime? DueDate { get; set; }

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketHistory> History { get; set; } = new List<TicketHistory>();

    /// <summary>
    /// Calculates the default SLA resolution due date in UTC based on ticket priority.
    /// </summary>
    public static DateTime CalculateDefaultDueDate(TicketPriority priority, DateTime utcNow) => priority switch
    {
        TicketPriority.Critical => utcNow.AddHours(2),
        TicketPriority.High => utcNow.AddHours(4),
        TicketPriority.Medium => utcNow.AddHours(8),
        TicketPriority.Low => utcNow.AddHours(24),
        _ => utcNow.AddHours(8)
    };

    /// <summary>
    /// Assigns the ticket to an employee and records the change in ticket history.
    /// </summary>
    public Result Assign(Guid assigneeId, Guid changedById, DateTime utcNow)
    {
        if (assigneeId == Guid.Empty)
        {
            return Result.Failure(new Error("Ticket.InvalidAssignee", "Assignee ID cannot be empty."));
        }

        if (Status == TicketStatus.Closed)
        {
            return Result.Failure(new Error("Ticket.Closed", "Cannot assign a closed ticket. Reopen it first."));
        }

        var oldAssignee = AssigneeId?.ToString();
        AssigneeId = assigneeId;

        History.Add(new TicketHistory
        {
            TicketId = Id,
            ChangedById = changedById,
            FieldName = nameof(AssigneeId),
            OldValue = oldAssignee,
            NewValue = assigneeId.ToString(),
            ChangedAt = utcNow
        });

        if (Status == TicketStatus.Open)
        {
            var oldStatus = Status;
            Status = TicketStatus.Assigned;
            History.Add(new TicketHistory
            {
                TicketId = Id,
                ChangedById = changedById,
                FieldName = nameof(Status),
                OldValue = oldStatus.ToString(),
                NewValue = Status.ToString(),
                ChangedAt = utcNow
            });
        }

        return Result.Success();
    }

    /// <summary>
    /// Transitions the ticket to a new lifecycle status while enforcing ITSM business rules.
    /// </summary>
    public Result TransitionStatus(TicketStatus newStatus, Guid changedById, DateTime utcNow)
    {
        if (Status == newStatus)
        {
            return Result.Failure(new Error("Ticket.SameStatus", $"Ticket is already in status '{newStatus}'."));
        }

        if (newStatus == TicketStatus.Closed && Status != TicketStatus.Resolved)
        {
            return Result.Failure(new Error("Ticket.MustBeResolvedBeforeClose", "Cannot close a ticket that has not been resolved."));
        }

        if (newStatus == TicketStatus.Assigned && AssigneeId is null)
        {
            return Result.Failure(new Error("Ticket.AssigneeRequired", "Ticket must have an assignee before moving to Assigned status."));
        }

        if (Status == TicketStatus.Closed && newStatus is not (TicketStatus.Open or TicketStatus.InProgress))
        {
            return Result.Failure(new Error("Ticket.InvalidTransition", $"A closed ticket can only be reopened to Open or InProgress, not '{newStatus}'."));
        }

        if (Status == TicketStatus.Resolved && newStatus is not (TicketStatus.Closed or TicketStatus.Open or TicketStatus.InProgress))
        {
            return Result.Failure(new Error("Ticket.InvalidTransition", $"A resolved ticket can only transition to Closed, Open, or InProgress, not '{newStatus}'."));
        }

        var oldStatus = Status;
        Status = newStatus;

        History.Add(new TicketHistory
        {
            TicketId = Id,
            ChangedById = changedById,
            FieldName = nameof(Status),
            OldValue = oldStatus.ToString(),
            NewValue = newStatus.ToString(),
            ChangedAt = utcNow
        });

        return Result.Success();
    }
}
