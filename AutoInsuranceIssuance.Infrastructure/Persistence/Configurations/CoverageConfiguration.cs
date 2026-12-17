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
            .HasColumnType("int")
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
        
        builder.Property(x => x.IsActive)
            .HasColumnName("CoverageIsActive")
            .HasColumnType("bit")
            .IsRequired();

        builder.HasData(
            new Coverage(
                "Responsabilidad civil", 
                "Cubre los daños causados a terceros.", 
                10000m,
                -1
            ),
            new Coverage(
                "Colisión", 
                "Cubre los daños a tu vehículo en caso de colisión.", 
                5000m,
                -2
            ),
            new Coverage(
                "Integral", 
                "Cubre los daños a tu vehículo por eventos no relacionados con colisiones.", 
                7000m,
                -3
                )
        );
    }
}