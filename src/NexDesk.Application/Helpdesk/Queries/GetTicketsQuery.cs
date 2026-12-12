namespace NexDesk.Application.Helpdesk.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Models;
using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Enums;

public record GetTicketsQuery(
    TicketStatus? Status = null,
    TicketPriority? Priority = null,
    TicketCategory? Category = null,
    string? Search = null) : IRequest<Result<List<TicketDto>>>;

public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, Result<List<TicketDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetTicketsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<TicketDto>>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Tickets
            .AsNoTracking()
            .AsQueryable();

        if (request.Status.HasValue)
        {
            query = query.Where(t => t.Status == request.Status.Value);
        }

        if (request.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == request.Priority.Value);
        }

        if (request.Category.HasValue)
        {
            query = query.Where(t => t.Category == request.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t =>
                t.TicketNumber.Contains(term) ||
                t.Title.Contains(term) ||
                t.Description.Contains(term));
        }

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketDto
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
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result.Success(tickets);
    }
}
