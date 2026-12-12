namespace NexDesk.Application.Helpdesk.Commands;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Helpdesk.Common;
using NexDesk.Domain.Common;
using NexDesk.Domain.Helpdesk.Entities;

public record CreateKnowledgeArticleCommand : IRequest<Result<Guid>>
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Guid? AuthorId { get; set; }
    public bool IsPublished { get; set; }
}

public class CreateKnowledgeArticleCommandValidator : AbstractValidator<CreateKnowledgeArticleCommand>
{
    public CreateKnowledgeArticleCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Article title is required.")
            .MaximumLength(200).WithMessage("Article title must not exceed 200 characters.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Article category is required.")
            .MaximumLength(100).WithMessage("Article category must not exceed 100 characters.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Article content is required.");
    }
}

public class CreateKnowledgeArticleCommandHandler : IRequestHandler<CreateKnowledgeArticleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public CreateKnowledgeArticleCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateKnowledgeArticleCommand request, CancellationToken cancellationToken)
    {
        var authorResult = await HelpdeskEmployeeResolver.ResolveEmployeeIdAsync(
            _context, _currentUser, request.AuthorId, "author", cancellationToken);
        if (authorResult.IsFailure)
        {
            return Result.Failure<Guid>(authorResult.Error);
        }

        var article = new KnowledgeArticle
        {
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            Category = request.Category.Trim(),
            AuthorId = authorResult.Value,
            IsPublished = request.IsPublished
        };

        _context.KnowledgeArticles.Add(article);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(article.Id);
    }
}

public record SetKnowledgeArticlePublishedCommand(Guid Id, bool IsPublished) : IRequest<Result>;

public class SetKnowledgeArticlePublishedCommandHandler : IRequestHandler<SetKnowledgeArticlePublishedCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public SetKnowledgeArticlePublishedCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(SetKnowledgeArticlePublishedCommand request, CancellationToken cancellationToken)
    {
        var article = await _context.KnowledgeArticles.FirstOrDefaultAsync(k => k.Id == request.Id, cancellationToken);
        if (article is null)
        {
            return Result.Failure(new Error("KnowledgeArticle.NotFound", "Knowledge article not found."));
        }

        article.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
