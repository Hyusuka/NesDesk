namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Finance.Enums;

public class Account : AuditableEntity
{
    public string AccountCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public AccountType AccountType { get; set; }

    public bool IsActive { get; set; } = true;
}
