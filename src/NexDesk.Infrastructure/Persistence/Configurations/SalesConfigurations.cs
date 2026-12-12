namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Sales.Entities;

public class QuotationConfiguration : IEntityTypeConfiguration<Quotation>
{
    public void Configure(EntityTypeBuilder<Quotation> builder)
    {
        builder.ToTable("Quotations", "sales");
        builder.HasKey(q => q.Id);

        builder.Property(q => q.QuotationNumber).IsRequired().HasMaxLength(50);
        builder.Property(q => q.TotalAmount).HasColumnType("decimal(18,4)");
        builder.Property(q => q.Notes).HasMaxLength(2000);

        builder.HasOne(q => q.Customer)
            .WithMany()
            .HasForeignKey(q => q.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(q => q.Items)
            .WithOne(i => i.Quotation)
            .HasForeignKey(i => i.QuotationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class QuotationItemConfiguration : IEntityTypeConfiguration<QuotationItem>
{
    public void Configure(EntityTypeBuilder<QuotationItem> builder)
    {
        builder.ToTable("QuotationItems", "sales");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(i => i.Discount).HasColumnType("decimal(18,4)");

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
{
    public void Configure(EntityTypeBuilder<SalesOrder> builder)
    {
        builder.ToTable("SalesOrders", "sales");
        builder.HasKey(so => so.Id);

        builder.Property(so => so.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(so => so.TotalAmount).HasColumnType("decimal(18,4)");
        builder.Property(so => so.Notes).HasMaxLength(2000);

        builder.HasOne(so => so.Customer)
            .WithMany()
            .HasForeignKey(so => so.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(so => so.Quotation)
            .WithMany()
            .HasForeignKey(so => so.QuotationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(so => so.Items)
            .WithOne(i => i.SalesOrder)
            .HasForeignKey(i => i.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SalesOrderItemConfiguration : IEntityTypeConfiguration<SalesOrderItem>
{
    public void Configure(EntityTypeBuilder<SalesOrderItem> builder)
    {
        builder.ToTable("SalesOrderItems", "sales");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(i => i.Discount).HasColumnType("decimal(18,4)");
        builder.Property(i => i.ShippedQuantity).HasColumnType("decimal(18,4)");

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CustomerInvoiceConfiguration : IEntityTypeConfiguration<CustomerInvoice>
{
    public void Configure(EntityTypeBuilder<CustomerInvoice> builder)
    {
        builder.ToTable("CustomerInvoices", "sales");
        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.InvoiceNumber).IsRequired().HasMaxLength(50);
        builder.Property(ci => ci.TotalAmount).HasColumnType("decimal(18,4)");
        builder.Property(ci => ci.AmountPaid).HasColumnType("decimal(18,4)");

        builder.HasOne(ci => ci.Customer)
            .WithMany()
            .HasForeignKey(ci => ci.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ci => ci.SalesOrder)
            .WithMany()
            .HasForeignKey(ci => ci.SalesOrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", "sales");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasColumnType("decimal(18,4)");
        builder.Property(p => p.TransactionReference).HasMaxLength(100);
        builder.Property(p => p.Notes).HasMaxLength(1000);

        builder.HasOne(p => p.CustomerInvoice)
            .WithMany()
            .HasForeignKey(p => p.CustomerInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments", "sales");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ShipmentNumber).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Carrier).HasMaxLength(100);
        builder.Property(s => s.TrackingNumber).HasMaxLength(100);
        builder.Property(s => s.Status).HasMaxLength(50);

        builder.HasOne(s => s.SalesOrder)
            .WithMany()
            .HasForeignKey(s => s.SalesOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
