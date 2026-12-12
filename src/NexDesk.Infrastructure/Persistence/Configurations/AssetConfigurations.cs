namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Assets.Entities;

public class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        builder.ToTable("AssetCategories", "assets");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.DepreciationRate).HasColumnType("decimal(5,4)");
    }
}

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("Assets", "assets");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AssetTag).IsRequired().HasMaxLength(50);
        builder.HasIndex(a => a.AssetTag).IsUnique();

        builder.Property(a => a.SerialNumber).HasMaxLength(100);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
        builder.Property(a => a.PurchasePrice).HasColumnType("decimal(18,4)");
        builder.Property(a => a.LocationId).HasMaxLength(50);

        builder.HasOne(a => a.Category)
            .WithMany()
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AssetAssignmentConfiguration : IEntityTypeConfiguration<AssetAssignment>
{
    public void Configure(EntityTypeBuilder<AssetAssignment> builder)
    {
        builder.ToTable("AssetAssignments", "assets");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.ConditionOut).HasMaxLength(500);
        builder.Property(a => a.ConditionIn).HasMaxLength(500);
        builder.Property(a => a.Notes).HasMaxLength(1000);

        builder.HasOne(a => a.Asset)
            .WithMany()
            .HasForeignKey(a => a.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Employee)
            .WithMany()
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AssetMaintenanceConfiguration : IEntityTypeConfiguration<AssetMaintenance>
{
    public void Configure(EntityTypeBuilder<AssetMaintenance> builder)
    {
        builder.ToTable("AssetMaintenances", "assets");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Provider).HasMaxLength(200);
        builder.Property(m => m.Cost).HasColumnType("decimal(18,4)");
        builder.Property(m => m.Description).HasMaxLength(1000);

        builder.HasOne(m => m.Asset)
            .WithMany()
            .HasForeignKey(m => m.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AssetTransferConfiguration : IEntityTypeConfiguration<AssetTransfer>
{
    public void Configure(EntityTypeBuilder<AssetTransfer> builder)
    {
        builder.ToTable("AssetTransfers", "assets");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Reason).HasMaxLength(1000);

        builder.HasOne(t => t.Asset)
            .WithMany()
            .HasForeignKey(t => t.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.FromEmployee)
            .WithMany()
            .HasForeignKey(t => t.FromEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ToEmployee)
            .WithMany()
            .HasForeignKey(t => t.ToEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AssetWarrantyConfiguration : IEntityTypeConfiguration<AssetWarranty>
{
    public void Configure(EntityTypeBuilder<AssetWarranty> builder)
    {
        builder.ToTable("AssetWarranties", "assets");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Provider).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Terms).HasMaxLength(2000);

        builder.HasOne(w => w.Asset)
            .WithMany()
            .HasForeignKey(w => w.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
