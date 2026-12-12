namespace NexDesk.Domain.Catalog.Entities;

using NexDesk.Domain.Common;
using System.Collections.Generic;

/// <summary>
/// Represents a category for grouping products.
/// </summary>
public class ProductCategory : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Self-referencing for hierarchical categories
    public Guid? ParentCategoryId { get; set; }
    public ProductCategory? ParentCategory { get; set; }
    
    public ICollection<ProductCategory> SubCategories { get; set; } = new List<ProductCategory>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
