namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.HumanResources.Entities;

public class LeaveTypeConfigConfiguration : IEntityTypeConfiguration<LeaveTypeConfig>
{
    public void Configure(EntityTypeBuilder<LeaveTypeConfig> builder)
    {
        builder.ToTable("LeaveTypeConfigs", "hr");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Description)
            .HasMaxLength(500);
    }
}
