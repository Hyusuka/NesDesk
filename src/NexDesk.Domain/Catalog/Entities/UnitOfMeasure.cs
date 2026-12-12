namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;
using System.Collections.Generic;

/// <summary>
/// Represents a unit of measure for products (e.g., PCS, KG, BOX, LITER).
/// </summary>
public class UnitOfMeasure : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // e.g. "PCS"
    public string Name { get; set; } = string.Empty; // e.g. "Pieces"
    
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
