namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Entities;
using NexDesk.Domain.Finance.Enums;

public class Expense : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime Date { get; set; }
    
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    
    public string? Description { get; set; }

    public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;

    public Guid? ApprovedById { get; set; }
    public Employee? ApprovedBy { get; set; }
}
