namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Procurement.Entities;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers", "procurement");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).IsRequired().HasMaxLength(300);
        builder.Property(s => s.Code).IsRequired().HasMaxLength(50);
        builder.Property(s => s.ContactPerson).HasMaxLength(200);
        builder.Property(s => s.Email).HasMaxLength(200);
        builder.Property(s => s.Phone).HasMaxLength(50);
        builder.Property(s => s.Address).HasMaxLength(2000);
        builder.Property(s => s.TaxId).HasMaxLength(100);
    }
}

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests", "procurement");
        builder.HasKey(pr => pr.Id);

        builder.Property(pr => pr.RequestNumber).IsRequired().HasMaxLength(50);
        builder.Property(pr => pr.Notes).HasMaxLength(2000);

        builder.HasMany(pr => pr.Items)
            .WithOne(i => i.PurchaseRequest)
            .HasForeignKey(i => i.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PurchaseRequestItemConfiguration : IEntityTypeConfiguration<PurchaseRequestItem>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestItem> builder)
    {
        builder.ToTable("PurchaseRequestItems", "procurement");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(i => i.EstimatedUnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(i => i.Notes).HasMaxLength(1000);

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("PurchaseOrders", "procurement");
        builder.HasKey(po => po.Id);

        builder.Property(po => po.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(po => po.TotalAmount).HasColumnType("decimal(18,4)");
        builder.Property(po => po.Notes).HasMaxLength(2000);

        builder.HasOne(po => po.Supplier)
            .WithMany()
            .HasForeignKey(po => po.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(po => po.Items)
            .WithOne(i => i.PurchaseOrder)
            .HasForeignKey(i => i.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.ToTable("PurchaseOrderItems", "procurement");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(i => i.ReceivedQuantity).HasColumnType("decimal(18,4)");

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("GoodsReceipts", "procurement");
        builder.HasKey(gr => gr.Id);

        builder.Property(gr => gr.ReceiptNumber).IsRequired().HasMaxLength(50);
        builder.Property(gr => gr.Notes).HasMaxLength(2000);

        builder.HasOne(gr => gr.PurchaseOrder)
            .WithMany()
            .HasForeignKey(gr => gr.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(gr => gr.Warehouse)
            .WithMany()
            .HasForeignKey(gr => gr.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(gr => gr.Items)
            .WithOne(i => i.GoodsReceipt)
            .HasForeignKey(i => i.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        builder.ToTable("GoodsReceiptItems", "procurement");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.QuantityReceived).HasColumnType("decimal(18,4)");

        builder.HasOne(i => i.PurchaseOrderItem)
            .WithMany()
            .HasForeignKey(i => i.PurchaseOrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SupplierInvoiceConfiguration : IEntityTypeConfiguration<SupplierInvoice>
{
    public void Configure(EntityTypeBuilder<SupplierInvoice> builder)
    {
        builder.ToTable("SupplierInvoices", "procurement");
        builder.HasKey(si => si.Id);

        builder.Property(si => si.InvoiceNumber).IsRequired().HasMaxLength(100);
        builder.Property(si => si.TotalAmount).HasColumnType("decimal(18,4)");

        builder.HasOne(si => si.Supplier)
            .WithMany()
            .HasForeignKey(si => si.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(si => si.PurchaseOrder)
            .WithMany()
            .HasForeignKey(si => si.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
