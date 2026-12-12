namespace NexDesk.Domain.Sales.Entities;

using NexDesk.Domain.Common;
using NexDesk.Domain.Sales.Enums;

public class Payment : AuditableEntity
{
    public Guid CustomerInvoiceId { get; set; }
    public CustomerInvoice CustomerInvoice { get; set; } = null!;

    public DateTime PaymentDate { get; set; }
    
    public decimal Amount { get; set; }
    
    public PaymentMethod PaymentMethod { get; set; }
    
    public string? TransactionReference { get; set; }
    
    public string? Notes { get; set; }
}
