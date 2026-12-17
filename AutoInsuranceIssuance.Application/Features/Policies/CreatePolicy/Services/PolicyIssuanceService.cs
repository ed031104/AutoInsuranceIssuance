using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Domain.Entities;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

public sealed class PolicyIssuanceService(
    IPolicyRepository repositoryPolicy
)
{
    public async Task<ResultT<Policy>> IssuePolicyAsync(
        Domain.Entities.Customer customer,
        Domain.Entities.Vehicle vehicle,
        IEnumerable<Domain.Entities.Coverage> coverages,
        decimal sumInsured,
        CancellationToken cancellationToken)
    {
        string numberPolicy = await repositoryPolicy.GeneratePolicyNumberAsync(cancellationToken);
        var existingPolicy = await repositoryPolicy.GetPolicy(numberPolicy, cancellationToken);
        if (existingPolicy is not null)
        {
            return ResultT<Policy>.Failure(new Error(
                ErrorCode.PolicyDuplicate,
                $"Policy with number {numberPolicy} already exists.",
                Errortype.Conflict));
        }

        var policy = Policy.Create(
            number: numberPolicy,
            customer: customer,
            vehicle: vehicle,
            dateOfIssue: DateTime.Now,
            sumInsured: sumInsured,
            isActive: true
        );
        policy.CalculateTotalPremium(coverages);

        var createdPolicy = await repositoryPolicy.CreatePolicy(policy, cancellationToken);
        if (createdPolicy is null)
        {
            return ResultT<Policy>.Failure(new Error(
                ErrorCode.PolicyCreationFailed,
                "Failed to create policy.",
                Errortype.BusinessRule));
        }

        return ResultT<Policy>.Success(createdPolicy);
    }
}
