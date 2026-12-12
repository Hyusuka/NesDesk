namespace NexDesk.Application.Helpdesk.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Models;
using NexDesk.Domain.Common;

public record GetKnowledgeArticlesQuery(
    string? Category = null,
    bool? PublishedOnly = null,
    string? Search = null) : IRequest<Result<List<KnowledgeArticleDto>>>;

public class GetKnowledgeArticlesQueryHandler : IRequestHandler<GetKnowledgeArticlesQuery, Result<List<KnowledgeArticleDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetKnowledgeArticlesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<KnowledgeArticleDto>>> Handle(GetKnowledgeArticlesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.KnowledgeArticles
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim();
            query = query.Where(k => k.Category == category);
        }

        if (request.PublishedOnly == true)
        {
            query = query.Where(k => k.IsPublished);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(k => k.Title.Contains(term) || k.Content.Contains(term) || k.Category.Contains(term));
        }

        var articles = await query
            .OrderByDescending(k => k.CreatedAt)
            .Select(k => new KnowledgeArticleDto
            {
                Id = k.Id,
                Title = k.Title,
                Content = k.Content,
                Category = k.Category,
                AuthorId = k.AuthorId,
                AuthorName = k.Author.FirstName + " " + k.Author.LastName,
                IsPublished = k.IsPublished,
                CreatedAt = k.CreatedAt,
                UpdatedAt = k.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return Result.Success(articles);
    }
}
