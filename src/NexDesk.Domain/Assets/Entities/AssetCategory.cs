namespace NexDesk.Domain.Assets.Entities;

using NexDesk.Domain.Common;

public class AssetCategory : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // E.g., straight-line depreciation rate per year
    public decimal DepreciationRate { get; set; }
    
    public bool IsActive { get; set; } = true;
}
