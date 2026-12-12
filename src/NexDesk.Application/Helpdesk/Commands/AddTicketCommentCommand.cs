namespace NexDesk.Application.Helpdesk.Commands;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Common;
using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Entities;

public record AddTicketCommentCommand : IRequest<Result<Guid>>
{
    public Guid TicketId { get; set; }
    public Guid? AuthorId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
}

public class AddTicketCommentCommandValidator : AbstractValidator<AddTicketCommentCommand>
{
    public AddTicketCommentCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Comment content is required.")
            .MaximumLength(2000).WithMessage("Comment content must not exceed 2000 characters.");
    }
}

public class AddTicketCommentCommandHandler : IRequestHandler<AddTicketCommentCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public AddTicketCommentCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(AddTicketCommentCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .AsNoTracking()
            .Where(t => t.Id == request.TicketId)
            .Select(t => new { t.Id, t.ReporterId })
            .FirstOrDefaultAsync(cancellationToken);

        if (ticket is null)
        {
            return Result.Failure<Guid>(new Error("Ticket.NotFound", "Ticket not found."));
        }

        var authorResult = await HelpdeskEmployeeResolver.ResolveEmployeeIdAsync(
            _context, _currentUser, request.AuthorId ?? ticket.ReporterId, "author", cancellationToken);
        if (authorResult.IsFailure)
        {
            return Result.Failure<Guid>(authorResult.Error);
        }

        var comment = new TicketComment
        {
            TicketId = request.TicketId,
            AuthorId = authorResult.Value,
            Content = request.Content.Trim(),
            IsInternal = request.IsInternal
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(comment.Id);
    }
}
