namespace NexDesk.Domain.Finance.Enums;

public enum AccountType
{
    Asset = 1,
    Liability = 2,
    Equity = 3,
    Revenue = 4,
    Expense = 5
}

public enum JournalEntryStatus
{
    Draft = 1,
    Posted = 2,
    Reversed = 3
}

public enum ReceivableStatus
{
    Open = 1,
    PartiallyPaid = 2,
    Paid = 3,
    BadDebt = 4
}

public enum PayableStatus
{
    Open = 1,
    PartiallyPaid = 2,
    Paid = 3,
    Cancelled = 4
}

public enum ExpenseStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Paid = 4
}
