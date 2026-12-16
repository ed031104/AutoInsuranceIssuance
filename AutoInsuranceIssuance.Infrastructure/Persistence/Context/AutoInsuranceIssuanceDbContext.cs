using AutoInsuranceIssuance.Domain.Entities;
using AutoInsuranceIssuance.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Context;

public class AutoInsuranceIssuanceDbContext : DbContext
{
    public AutoInsuranceIssuanceDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Coverage> Coverages { get; set; }
    public DbSet<Policy> Policies { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.HasSequence<int>("PolicyNumberSequence", "dbo")
            .StartsAt(1)
            .IncrementsBy(1);
        
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AutoInsuranceIssuanceDbContext).Assembly);
    }
}