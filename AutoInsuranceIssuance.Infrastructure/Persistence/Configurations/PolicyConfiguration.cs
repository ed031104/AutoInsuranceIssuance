using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Configurations;

public class PolicyConfiguration
    : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.ToTable("Policies", "dbo");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("PolicyId")
            .ValueGeneratedOnAdd();

        builder.HasIndex(x => x.Number)
            .IsUnique();
        
        builder.Property(x => x.Number)
            .HasColumnName("PolicyNumber")
            .IsRequired();

        builder.Property(x => x.DateOfIssue)
            .HasColumnType("datetime")
            .HasColumnName("PolicyDateOfIssue")
            .IsRequired();

        builder.Property(x => x.SumInsured)
            .HasColumnType("decimal(18,2)")
            .HasColumnName("PolicySumInsured")
            .IsRequired();

        builder.Property(x => x.TotalPremium)
            .HasColumnType("decimal(18,2)")
            .HasColumnName("PolicyTotalPremium")
            .IsRequired();
        
        builder.Property(x => x.IsActive)
            .HasColumnName("PolicyIsActive")
            .HasColumnType("bit")
            .IsRequired();

        builder.HasOne(p => p.Customer)
            .WithMany(c => c.Policies)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Vehicle)
            .WithMany(v => v.Policies)
            .HasForeignKey(p => p.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Coverages)
            .WithMany(c => c.Policies)
            .UsingEntity(j => j.ToTable("PolicyCoverages", "dbo"));
    }
}