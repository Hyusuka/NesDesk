namespace NexDesk.Domain.Organization.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a legal entity or company/subsidiary within the ERP system.
/// </summary>
public class Company : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public Guid? DefaultCurrencyId { get; set; }
    public Currency? DefaultCurrency { get; set; }

    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
