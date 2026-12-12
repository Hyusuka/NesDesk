namespace NexDesk.Application.Helpdesk.Commands;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Common;
using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Enums;

public record UpdateTicketStatusCommand : IRequest<Result>
{
    public Guid TicketId { get; set; }
    public TicketStatus Status { get; set; }
    public Guid? ChangedById { get; set; }
}

public class UpdateTicketStatusCommandValidator : AbstractValidator<UpdateTicketStatusCommand>
{
    public UpdateTicketStatusCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}

public class UpdateTicketStatusCommandHandler : IRequestHandler<UpdateTicketStatusCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTime _dateTime;

    public UpdateTicketStatusCommandHandler(
        IApplicationDbContext context,
        ICurrentUser currentUser,
        IDateTime dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(UpdateTicketStatusCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .Include(t => t.History)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
        {
            return Result.Failure(new Error("Ticket.NotFound", "Ticket not found."));
        }

        var fallbackActorId = request.ChangedById ?? ticket.AssigneeId ?? ticket.ReporterId;
        var changedByResult = await HelpdeskEmployeeResolver.ResolveEmployeeIdAsync(
            _context, _currentUser, fallbackActorId, "actor", cancellationToken);
        if (changedByResult.IsFailure)
        {
            return Result.Failure(changedByResult.Error);
        }

        var transitionResult = ticket.TransitionStatus(request.Status, changedByResult.Value, _dateTime.UtcNow);
        if (transitionResult.IsFailure)
        {
            return transitionResult;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
