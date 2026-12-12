namespace NexDesk.Domain.HumanResources.Enums;

public enum EmploymentStatus
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3,
    Internship = 4,
    OnLeave = 5,
    Terminated = 6
}

public enum LeaveType
{
    Annual = 1,
    Sick = 2,
    Maternity = 3,
    Paternity = 4,
    Unpaid = 5,
    Other = 6
}

public enum LeaveStatus
{
    Draft = 1,
    PendingManager = 2,
    PendingHR = 3,
    Approved = 4,
    Rejected = 5,
    Cancelled = 6
}
