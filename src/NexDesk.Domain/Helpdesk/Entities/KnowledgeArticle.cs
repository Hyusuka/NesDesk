namespace NexDesk.Domain.Helpdesk.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;

public class KnowledgeArticle : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    public Guid AuthorId { get; set; }
    public Employee Author { get; set; } = null!;

    public bool IsPublished { get; set; } = false;
}
