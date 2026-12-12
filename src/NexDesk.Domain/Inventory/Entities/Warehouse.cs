namespace NexDesk.Domain.Inventory.Entities;

using NexDesk.Domain.Common;
using System.Collections.Generic;

public class Warehouse : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Simplistic address for now
    public string? Address { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public ICollection<WarehouseLocation> Locations { get; set; } = new List<WarehouseLocation>();
}
