namespace NexDesk.Application.Helpdesk.Commands;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Common;
using NexDesk.Domain.Common;

public record AssignTicketCommand : IRequest<Result>
{
    public Guid TicketId { get; set; }
    public Guid AssigneeId { get; set; }
    public Guid? ChangedById { get; set; }
}

public class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    public AssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.AssigneeId).NotEmpty().WithMessage("Assignee employee ID is required.");
    }
}

public class AssignTicketCommandHandler : IRequestHandler<AssignTicketCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTime _dateTime;

    public AssignTicketCommandHandler(
        IApplicationDbContext context,
        ICurrentUser currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .Include(t => t.History)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
        {
            return Result.Failure(new Error("Ticket.NotFound", "Ticket not found."));
        }

        var assigneeExists = await _context.Employees.AnyAsync(e => e.Id == request.AssigneeId, cancellationToken);
        if (!assigneeExists)
        {
            return Result.Failure(new Error("Ticket.AssigneeNotFound", "The specified assignee employee does not exist."));
        }

        var changedByResult = await HelpdeskEmployeeResolver.ResolveEmployeeIdAsync(
            _context, _currentUser, request.ChangedById ?? request.AssigneeId, "actor", cancellationToken);
        if (changedByResult.IsFailure)
        {
            return Result.Failure(changedByResult.Error);
        }

        var assignResult = ticket.Assign(request.AssigneeId, changedByResult.Value, _dateTime.UtcNow);
        if (assignResult.IsFailure)
        {
            return assignResult;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
