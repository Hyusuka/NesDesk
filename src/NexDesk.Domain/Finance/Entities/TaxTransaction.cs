namespace NexDesk.Domain.Finance.Entities;

using NexDesk.Domain.Common;

public class TaxTransaction : AuditableEntity
{
    public DateTime Date { get; set; }
    
    public string TaxType { get; set; } = string.Empty; // e.g. VAT, Sales Tax
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    
    public string? Reference { get; set; }
}
