namespace NexDesk.Domain.Helpdesk.Enums;

public enum TicketStatus
{
    Open = 1,
    Assigned = 2,
    InProgress = 3,
    WaitingUser = 4,
    Resolved = 5,
    Closed = 6
}

public enum TicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TicketCategory
{
    Network = 1,
    Hardware = 2,
    Software = 3,
    Account = 4,
    Security = 5,
    Server = 6,
    Database = 7,
    Other = 8
}
