namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Finance.Entities;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", "finance");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountCode).IsRequired().HasMaxLength(50);
        builder.HasIndex(a => a.AccountCode).IsUnique();

        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Description).HasMaxLength(1000);
    }
}

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("JournalEntries", "finance");
        builder.HasKey(j => j.Id);

        builder.Property(j => j.EntryNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(j => j.EntryNumber).IsUnique();

        builder.Property(j => j.Reference).HasMaxLength(100);
        builder.Property(j => j.Description).HasMaxLength(2000);

        builder.HasMany(j => j.Lines)
            .WithOne(l => l.JournalEntry)
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines", "finance");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Description).HasMaxLength(1000);
        builder.Property(l => l.DebitAmount).HasColumnType("decimal(18,4)");
        builder.Property(l => l.CreditAmount).HasColumnType("decimal(18,4)");

        builder.HasOne(l => l.Account)
            .WithMany()
            .HasForeignKey(l => l.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ReceivableConfiguration : IEntityTypeConfiguration<Receivable>
{
    public void Configure(EntityTypeBuilder<Receivable> builder)
    {
        builder.ToTable("Receivables", "finance");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.InvoiceNumber).IsRequired().HasMaxLength(50);
        builder.Property(r => r.Amount).HasColumnType("decimal(18,4)");
        builder.Property(r => r.AmountPaid).HasColumnType("decimal(18,4)");

        builder.HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PayableConfiguration : IEntityTypeConfiguration<Payable>
{
    public void Configure(EntityTypeBuilder<Payable> builder)
    {
        builder.ToTable("Payables", "finance");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.InvoiceNumber).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Amount).HasColumnType("decimal(18,4)");
        builder.Property(p => p.AmountPaid).HasColumnType("decimal(18,4)");

        builder.HasOne(p => p.Supplier)
            .WithMany()
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses", "finance");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Category).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Amount).HasColumnType("decimal(18,4)");
        builder.Property(e => e.Description).HasMaxLength(2000);

        builder.HasOne(e => e.Employee)
            .WithMany()
            .HasForeignKey(e => e.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ApprovedBy)
            .WithMany()
            .HasForeignKey(e => e.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class RevenueConfiguration : IEntityTypeConfiguration<Revenue>
{
    public void Configure(EntityTypeBuilder<Revenue> builder)
    {
        builder.ToTable("Revenues", "finance");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Category).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Amount).HasColumnType("decimal(18,4)");
        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.Reference).HasMaxLength(100);
    }
}

public class TaxTransactionConfiguration : IEntityTypeConfiguration<TaxTransaction>
{
    public void Configure(EntityTypeBuilder<TaxTransaction> builder)
    {
        builder.ToTable("TaxTransactions", "finance");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.TaxType).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Rate).HasColumnType("decimal(18,4)");
        builder.Property(t => t.Amount).HasColumnType("decimal(18,4)");
        builder.Property(t => t.Reference).HasMaxLength(100);
    }
}
