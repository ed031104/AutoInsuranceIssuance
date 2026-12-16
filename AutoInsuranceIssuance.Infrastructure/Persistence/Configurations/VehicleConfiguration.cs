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
        
        builder.Property(x => x.Name)
            .HasColumnName("VehicleName")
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
        
        builder.HasData(
            new Vehicle(
                -1, 
                "Toyota Camry", 
                "LE", 
                "2020", 
                25000m
            ),
            new Vehicle(
                -2, 
                "Honda Accord", 
                "EX", 
                "2019", 
                22000m
            ),
            new Vehicle(
                -3, 
                "Ford Mustang", 
                "GT", 
                "2021", 
                35000m
            )
        );
    }
}