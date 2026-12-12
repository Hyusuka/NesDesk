namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Finance.Enums;

public class JournalEntry : AuditableEntity
{
    public string EntryNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    
    public string? Reference { get; set; }
    public string? Description { get; set; }

    public JournalEntryStatus Status { get; set; } = JournalEntryStatus.Draft;

    public ICollection<JournalEntryLine> Lines { get; set; } = new List<JournalEntryLine>();
}
