namespace NexDesk.Application.Finance.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Finance.Entities;
using NexDesk.Domain.Finance.Enums;

public record CreateJournalEntryCommand : IRequest<Result<Guid>>
{
    public DateTime Date { get; set; }
    public string? Reference { get; set; }
    public string? Description { get; set; }
    
    public List<CreateJournalEntryLineCommand> Lines { get; set; } = new();
}

public record CreateJournalEntryLineCommand
{
    public Guid AccountId { get; set; }
    public string? Description { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
}

public class CreateJournalEntryCommandHandler : IRequestHandler<CreateJournalEntryCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateJournalEntryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        if (request.Lines == null || request.Lines.Count < 2)
        {
            return Result.Failure<Guid>(new Error("JournalEntry.Validation", "A journal entry must have at least two lines."));
        }

        var totalDebit = request.Lines.Sum(l => l.DebitAmount);
        var totalCredit = request.Lines.Sum(l => l.CreditAmount);

        if (totalDebit != totalCredit)
        {
            return Result.Failure<Guid>(new Error("JournalEntry.Validation", "Total debits must equal total credits."));
        }

        if (totalDebit <= 0)
        {
            return Result.Failure<Guid>(new Error("JournalEntry.Validation", "Journal entry must have a non-zero amount."));
        }

        string entryNumber = $"JE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

        var entry = new JournalEntry
        {
            EntryNumber = entryNumber,
            Date = request.Date,
            Reference = request.Reference,
            Description = request.Description,
            Status = JournalEntryStatus.Posted
        };

        foreach (var line in request.Lines)
        {
            entry.Lines.Add(new JournalEntryLine
            {
                AccountId = line.AccountId,
                Description = line.Description,
                DebitAmount = line.DebitAmount,
                CreditAmount = line.CreditAmount
            });
        }

        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(entry.Id);
    }
}
