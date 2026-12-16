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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoverageConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VehicleConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PolicyConfiguration).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}