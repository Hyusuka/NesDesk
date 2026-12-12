namespace NexDesk.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexDesk.Domain.Crm.Entities;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers", "crm");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(c => c.RegistrationNumber)
            .HasMaxLength(100);
            
        builder.Property(c => c.TaxNumber)
            .HasMaxLength(100);
            
        builder.Property(c => c.Email)
            .HasMaxLength(200);
            
        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(50);
            
        builder.Property(c => c.Website)
            .HasMaxLength(250);
            
        builder.Property(c => c.Notes)
            .HasMaxLength(2000);
            
        builder.HasMany(c => c.Contacts)
            .WithOne(cc => cc.Customer)
            .HasForeignKey(cc => cc.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(c => c.Addresses)
            .WithOne(ca => ca.Customer)
            .HasForeignKey(ca => ca.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(c => c.Interactions)
            .WithOne(ci => ci.Customer)
            .HasForeignKey(ci => ci.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
{
    public void Configure(EntityTypeBuilder<CustomerContact> builder)
    {
        builder.ToTable("CustomerContacts", "crm");
        
        builder.HasKey(cc => cc.Id);
        
        builder.Property(cc => cc.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(cc => cc.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(cc => cc.Email)
            .HasMaxLength(200);
            
        builder.Property(cc => cc.PhoneNumber)
            .HasMaxLength(50);
            
        builder.Property(cc => cc.JobTitle)
            .HasMaxLength(100);
    }
}

public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses", "crm");
        
        builder.HasKey(ca => ca.Id);
        
        builder.Property(ca => ca.AddressLine1)
            .IsRequired()
            .HasMaxLength(250);
            
        builder.Property(ca => ca.AddressLine2)
            .HasMaxLength(250);
            
        builder.Property(ca => ca.City)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(ca => ca.State)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(ca => ca.PostalCode)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(ca => ca.Country)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(ca => ca.AddressType)
            .IsRequired()
            .HasMaxLength(50);
    }
}

public class CustomerInteractionConfiguration : IEntityTypeConfiguration<CustomerInteraction>
{
    public void Configure(EntityTypeBuilder<CustomerInteraction> builder)
    {
        builder.ToTable("CustomerInteractions", "crm");
        
        builder.HasKey(ci => ci.Id);
        
        builder.Property(ci => ci.Notes)
            .IsRequired()
            .HasMaxLength(2000);
    }
}
