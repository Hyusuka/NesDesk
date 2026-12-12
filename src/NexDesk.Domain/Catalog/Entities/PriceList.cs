namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;
using System.Collections.Generic;

/// <summary>
/// Represents a price list (e.g. Retail, Wholesale, Summer Promo).
/// </summary>
public class PriceList : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "USD";
    public bool IsActive { get; set; } = true;
    
    public ICollection<PriceListItem> Items { get; set; } = new List<PriceListItem>();
}
