using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Configurations;

public class CoverageConfiguration 
    : IEntityTypeConfiguration<Coverage>
{
    public void Configure(EntityTypeBuilder<Coverage> builder)
    {
        builder.ToTable("Coverages", "dbo");
        
        builder.HasKey(x => x.Id);  
        
        builder.Property(x => x.Id)
            .HasColumnName("CoverageId")
            .ValueGeneratedOnAdd();
        
        builder.Property(x => x.Name)
            .HasColumnName("CoverageName")
            .HasColumnType("nvarchar")
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(x => x.Description)
            .HasColumnName("CoverageDescription")
            .HasColumnType("nvarchar")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Ammount)
            .HasColumnName("CoverageAmount")
            .IsRequired()
            .HasColumnType("decimal(18,2)");
    }
}