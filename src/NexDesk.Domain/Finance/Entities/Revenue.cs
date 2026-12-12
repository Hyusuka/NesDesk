namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;

public class Revenue : AuditableEntity
{
    public DateTime Date { get; set; }
    
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    
    public string? Description { get; set; }
    public string? Reference { get; set; }
}
