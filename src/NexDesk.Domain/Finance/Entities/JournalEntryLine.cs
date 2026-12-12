namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;

public class JournalEntryLine : AuditableEntity
{
    public Guid JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;

    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public string? Description { get; set; }

    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
}
