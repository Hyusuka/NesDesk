namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.HumanResources.Entities;

public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.ToTable("LeaveBalances", "hr");

        builder.HasKey(lb => lb.Id);

        builder.HasIndex(lb => new { lb.EmployeeId, lb.LeaveTypeConfigId, lb.Year }).IsUnique();

        builder.Property(lb => lb.TotalDays)
            .HasPrecision(5, 2);

        builder.Property(lb => lb.UsedDays)
            .HasPrecision(5, 2);

        builder.Ignore(lb => lb.RemainingDays);

        builder.HasOne(lb => lb.Employee)
            .WithMany()
            .HasForeignKey(lb => lb.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(lb => lb.LeaveTypeConfig)
            .WithMany()
            .HasForeignKey(lb => lb.LeaveTypeConfigId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
