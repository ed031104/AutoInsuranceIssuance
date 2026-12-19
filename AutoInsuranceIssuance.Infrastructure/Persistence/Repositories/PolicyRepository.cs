using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Infrastructure.Persistence.Context;
using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Repositories;

public class PolicyRepository(IDbContextFactory<AutoInsuranceIssuanceDbContext> dbContextFactory)
    : IPolicyRepository
{
    public async Task<Policy?> GetPolicy(string policyNumber, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Policies
            .Include(p => p.Customer)
            .Include(p => p.Vehicle)
            .Include(p => p.Coverages)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Number == policyNumber, cancellationToken);
    }

    public async Task<Policy?> GetPolicy(int policyNumber, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Policies
            .Where(p => p.IsActive)
            .Include(p => p.Customer)
            .Include(p => p.Vehicle)
            .Include(p => p.Coverages)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == policyNumber, cancellationToken);
    }

    public async Task<IEnumerable<Policy>> GetPolicies(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Policies
            .Where(p => p.IsActive)
            .Include(p => p.Customer)
            .Include(p => p.Vehicle)
            .Include(p => p.Coverages)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Policy> CreatePolicy(Policy policy, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (policy.Customer is not null)
            context.Entry(policy.Customer).State = EntityState.Unchanged;

        if (policy.Vehicle is not null)
            context.Entry(policy.Vehicle).State = policy.Vehicle.Id == 0
                ? EntityState.Added
                : EntityState.Unchanged;

        foreach (var coverage in policy.Coverages)
        {
            context.Entry(coverage).State = EntityState.Unchanged;
        }

        context.Policies.Add(policy);
        await context.SaveChangesAsync(cancellationToken);
        return policy;
    }

    public async Task<Policy> UpdatePolicy(Policy policy, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Policies.Update(policy);
        await context.SaveChangesAsync(cancellationToken);
        return policy;
    }

    public async Task<Policy> CancelPolicy(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var policy = await context.Policies.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, cancellationToken);
        if(policy == null)
        {
            throw new InvalidOperationException($"Policy with ID {id} not found or already cancelled.");
        }
        policy.Cancel();
        context.Policies.Update(policy);
        await context.SaveChangesAsync(cancellationToken);
        return policy;
    }

    public async Task<string> GeneratePolicyNumberAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var connection = context.Database.GetDbConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT NEXT VALUE FOR PolicyNumberSequence";

        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        var nextValue = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));

        return $"POL-{DateTime.UtcNow.Year}-{nextValue:D6}";
    }
}