using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Configurations;

public class VehicleConfiguration
    :IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles", "dbo");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("VehicleId")
            .ValueGeneratedOnAdd();
        
        builder.HasIndex(x => x.Plate)
            .IsUnique();
        
        builder.Property(x => x.Plate)
            .HasColumnName("VehiclePlate")
            .HasColumnType("nvarchar")
            .HasMaxLength(128)
            .IsRequired();
        
        builder.Property(x => x.Brand)
            .HasColumnName("VehicleBrand")
            .HasColumnType("nvarchar")
            .HasMaxLength(128)
            .IsRequired();
        
        builder.Property(x => x.Model)
            .HasColumnName("VehicleModel")
            .HasColumnType("nvarchar")
            .HasMaxLength(128)
            .IsRequired();
        
        builder.Property(x => x.Year)
            .HasColumnName("VehicleYear")
            .HasColumnType("nvarchar")
            .HasMaxLength(4);
        
        builder.Property(x => x.CommercialValue)
            .HasColumnName("VehicleCommercialValue")
            .HasColumnType("decimal(18,2)");
        
        builder.Property(x => x.IsActive)
            .HasColumnName("VehicleIsActive")
            .HasColumnType("bit")
            .IsRequired();

        builder.HasData(
            new Vehicle(
                "0012-120M",
                "Toyota",
                "Camry",
                "2020",
                25000m,
                true,
                -1
            ),
            new Vehicle(
                "ABC-5678",
                "Honda",
                "Accord",
                "2019",
                22000m,
                true,
                -2
            ),
            new Vehicle(
                "ABC-1234",
                "Ford",
                "Mustang",
                "2021",
                35000m,
                true,
                -3
            )
        );
    }
}