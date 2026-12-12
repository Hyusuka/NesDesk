namespace NexDesk.Application.Helpdesk.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Models;
using NexDesk.Domain.Common;

public record GetTicketByIdQuery(Guid Id) : IRequest<Result<TicketDetailDto>>;

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, Result<TicketDetailDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTicketByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TicketDetailDto>> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .Select(t => new TicketDetailDto
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                Category = t.Category,
                ReporterId = t.ReporterId,
                ReporterName = t.Reporter.FirstName + " " + t.Reporter.LastName,
                AssigneeId = t.AssigneeId,
                AssigneeName = t.Assignee != null ? t.Assignee.FirstName + " " + t.Assignee.LastName : null,
                AssetId = t.AssetId,
                AssetTag = t.Asset != null ? t.Asset.AssetTag : null,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                Comments = t.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new TicketCommentDto
                    {
                        Id = c.Id,
                        TicketId = c.TicketId,
                        AuthorId = c.AuthorId,
                        AuthorName = c.Author.FirstName + " " + c.Author.LastName,
                        Content = c.Content,
                        IsInternal = c.IsInternal,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList(),
                History = t.History
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => new TicketHistoryDto
                    {
                        Id = h.Id,
                        TicketId = h.TicketId,
                        ChangedById = h.ChangedById,
                        ChangedByName = h.ChangedBy.FirstName + " " + h.ChangedBy.LastName,
                        FieldName = h.FieldName,
                        OldValue = h.OldValue,
                        NewValue = h.NewValue,
                        ChangedAt = h.ChangedAt
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (ticket is null)
        {
            return Result.Failure<TicketDetailDto>(new Error("Ticket.NotFound", "Ticket not found."));
        }

        return Result.Success(ticket);
    }
}
