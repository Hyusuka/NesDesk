namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.HumanResources.Entities;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.ToTable("LeaveRequests", "hr");

        builder.HasKey(lr => lr.Id);

        builder.Property(lr => lr.Reason)
            .HasMaxLength(1000);

        builder.Property(lr => lr.RequestedDays)
            .HasPrecision(5, 2);

        builder.HasOne(lr => lr.Employee)
            .WithMany()
            .HasForeignKey(lr => lr.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(lr => lr.LeaveTypeConfig)
            .WithMany()
            .HasForeignKey(lr => lr.LeaveTypeConfigId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
