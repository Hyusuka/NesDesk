namespace NexDesk.Application.Helpdesk.Commands;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Common;
using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Entities;
using NexDesk.Domain.Helpdesk.Enums;

public record CreateTicketCommand : IRequest<Result<Guid>>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketCategory Category { get; set; } = TicketCategory.Software;
    public Guid? ReporterId { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? AssetId { get; set; }
    public DateTime? DueDate { get; set; }
}

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Ticket title is required.")
            .MaximumLength(200).WithMessage("Ticket title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Ticket description is required.")
            .MaximumLength(4000).WithMessage("Ticket description must not exceed 4000 characters.");

        RuleFor(x => x.Priority).IsInEnum();
        RuleFor(x => x.Category).IsInEnum();
    }
}

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTime _dateTime;

    public CreateTicketCommandHandler(
        IApplicationDbContext context,
        ICurrentUser currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result<Guid>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var reporterResult = await HelpdeskEmployeeResolver.ResolveEmployeeIdAsync(
            _context, _currentUser, request.ReporterId, "reporter", cancellationToken);
        if (reporterResult.IsFailure)
        {
            return Result.Failure<Guid>(reporterResult.Error);
        }

        if (request.AssigneeId.HasValue)
        {
            var assigneeExists = await _context.Employees.AnyAsync(e => e.Id == request.AssigneeId.Value, cancellationToken);
            if (!assigneeExists)
            {
                return Result.Failure<Guid>(new Error("Ticket.AssigneeNotFound", "The specified assignee employee does not exist."));
            }
        }

        if (request.AssetId.HasValue)
        {
            var assetExists = await _context.Assets.AnyAsync(a => a.Id == request.AssetId.Value, cancellationToken);
            if (!assetExists)
            {
                return Result.Failure<Guid>(new Error("Ticket.AssetNotFound", "The specified asset does not exist."));
            }
        }

        var now = _dateTime.UtcNow;
        var ticketNumber = $"INC-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        var ticket = new Ticket
        {
            TicketNumber = ticketNumber,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = request.Priority,
            Category = request.Category,
            Status = TicketStatus.Open,
            ReporterId = reporterResult.Value,
            AssetId = request.AssetId,
            DueDate = request.DueDate ?? Ticket.CalculateDefaultDueDate(request.Priority, now)
        };

        ticket.History.Add(new TicketHistory
        {
            TicketId = ticket.Id,
            ChangedById = reporterResult.Value,
            FieldName = nameof(Ticket.Status),
            OldValue = null,
            NewValue = TicketStatus.Open.ToString(),
            ChangedAt = now
        });

        if (request.AssigneeId.HasValue)
        {
            var assignResult = ticket.Assign(request.AssigneeId.Value, reporterResult.Value, now);
            if (assignResult.IsFailure)
            {
                return Result.Failure<Guid>(assignResult.Error);
            }
        }

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(ticket.Id);
    }
}
