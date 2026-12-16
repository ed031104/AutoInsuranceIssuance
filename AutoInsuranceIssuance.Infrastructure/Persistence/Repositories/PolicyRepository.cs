using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Infrastructure.Persistence.Context;
using AutoInsuranceIssuance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Repositories;

public class PolicyRepository(IDbContextFactory<AutoInsuranceIssuanceDbContext> dbContextFactory)
    : IPolicyRepository
{
    public Task<Policy> GetPolicy(string policyNumber, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Policy> GetPolicy(int policyNumber, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Policy>> GetPolicies(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Policy> CreatePolicy(Policy policy, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Policy> UpdatePolicy(Policy policy, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}