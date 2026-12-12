namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Inventory.Entities;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses", "inventory");
        
        builder.HasKey(w => w.Id);
        
        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(w => w.Description)
            .HasMaxLength(1000);
            
        builder.Property(w => w.Address)
            .HasMaxLength(2000);
            
        builder.HasMany(w => w.Locations)
            .WithOne(l => l.Warehouse)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class WarehouseLocationConfiguration : IEntityTypeConfiguration<WarehouseLocation>
{
    public void Configure(EntityTypeBuilder<WarehouseLocation> builder)
    {
        builder.ToTable("WarehouseLocations", "inventory");
        
        builder.HasKey(l => l.Id);
        
        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(l => l.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(l => l.Aisle)
            .HasMaxLength(50);
            
        builder.Property(l => l.Rack)
            .HasMaxLength(50);
            
        builder.Property(l => l.Shelf)
            .HasMaxLength(50);
            
        builder.Property(l => l.Bin)
            .HasMaxLength(50);
    }
}

public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("InventoryItems", "inventory");
        
        builder.HasKey(i => i.Id);
        
        builder.HasOne(i => i.WarehouseLocation)
            .WithMany()
            .HasForeignKey(i => i.WarehouseLocationId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(i => i.ProductVariant)
            .WithMany()
            .HasForeignKey(i => i.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.Property(i => i.SerialNumber)
            .HasMaxLength(100);
            
        builder.Property(i => i.BatchNumber)
            .HasMaxLength(100);
            
        builder.Property(i => i.QuantityOnHand)
            .HasColumnType("decimal(18,4)");
            
        builder.Property(i => i.QuantityReserved)
            .HasColumnType("decimal(18,4)");
            
        builder.Property(i => i.AverageCost)
            .HasColumnType("decimal(18,4)");
    }
}

public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransactions", "inventory");
        
        builder.HasKey(t => t.Id);
        
        builder.HasOne(t => t.InventoryItem)
            .WithMany()
            .HasForeignKey(t => t.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.Property(t => t.Quantity)
            .HasColumnType("decimal(18,4)");
            
        builder.Property(t => t.ReferenceNumber)
            .HasMaxLength(100);
            
        builder.Property(t => t.Notes)
            .HasMaxLength(1000);
    }
}

public class StockAdjustmentConfiguration : IEntityTypeConfiguration<StockAdjustment>
{
    public void Configure(EntityTypeBuilder<StockAdjustment> builder)
    {
        builder.ToTable("StockAdjustments", "inventory");
        
        builder.HasKey(a => a.Id);
        
        builder.HasOne(a => a.Warehouse)
            .WithMany()
            .HasForeignKey(a => a.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.Property(a => a.Status)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(a => a.Notes)
            .HasMaxLength(1000);
    }
}

public class StockTransferConfiguration : IEntityTypeConfiguration<StockTransfer>
{
    public void Configure(EntityTypeBuilder<StockTransfer> builder)
    {
        builder.ToTable("StockTransfers", "inventory");
        
        builder.HasKey(t => t.Id);
        
        builder.HasOne(t => t.FromWarehouse)
            .WithMany()
            .HasForeignKey(t => t.FromWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.ToWarehouse)
            .WithMany()
            .HasForeignKey(t => t.ToWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.Property(t => t.Status)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(t => t.Reference)
            .HasMaxLength(100);
    }
}
