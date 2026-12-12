namespace NexDesk.Domain.Organization.Entities;

using NexDesk.Domain.Common;

/// <summary>
/// Represents a currency used in the ERP system.
/// </summary>
public class Currency : AuditableEntity
{
    /// <summary>
    /// The 3-letter ISO currency code (e.g., USD, IDR, EUR).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The name of the currency (e.g., US Dollar, Indonesian Rupiah).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The symbol of the currency (e.g., $, Rp, €).
    /// </summary>
    public string Symbol { get; set; } = string.Empty;
}
