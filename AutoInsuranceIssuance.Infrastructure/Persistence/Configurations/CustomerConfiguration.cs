using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers", "dbo");
        
        builder.HasKey(x => x.Id);  
        
        builder.Property(x => x.Id)
            .HasColumnName("CustomerId")
            .HasColumnType("nvarchar")
            .HasMaxLength(30)
            .ValueGeneratedOnAdd();
        
        builder.Property(x => x.Name)
            .HasColumnName("CustomerName")
            .HasColumnType("nvarchar")
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(x => x.Identification)
            .HasColumnName("CustomerIdentification")
            .HasColumnType("nvarchar")
            .IsRequired()
            .HasMaxLength(30);
        
        builder.Property(x => x.Email)
            .HasColumnName("CustomerEmail")
            .HasColumnType("nvarchar")
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(x => x.IsActive)
            .HasColumnName("CustomerIsActive")
            .HasColumnType("bit")
            .IsRequired();

        builder.HasData(
            new Customer(
                1, 
                "John Doe", 
                "123456789", 
                "john.doe@example.com"
            )
        );
    }
}