using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;
using Microsoft.Extensions.Logging;

namespace AutoInsuranceIssuance.Application.Features.Policies.GetPolicies;

public sealed class GetPoliciesUseCase(
    IPolicyRepository _policyRepository,
    ILogger<GetPoliciesUseCase> _logger)
{
    public async Task<ResultT<IReadOnlyList<GetPolicyResponse>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        try
        {
            var policies = await _policyRepository.GetPolicies(cancellationToken);
            var responseList = new List<GetPolicyResponse>();

            foreach (var policy in policies)
            {
                var response = new GetPolicyResponse(
                    policy.Id,
                    policy.Number,
                    policy.Customer.Name,
                    policy.Customer.Identification,
                    policy.DateOfIssue,
                    new DetailsPolicyResponse(
                        policy.TotalPremium,
                        policy.SumInsured,
                        policy.IsActive,
                        new VehicleResponse(
                            policy.Vehicle.Brand,
                            policy.Vehicle.Model,
                            policy.Vehicle.Year,
                            policy.Vehicle.Plate,
                            policy.Vehicle.CommercialValue
                        ),
                        policy.Coverages.Select(c => new CoverageResponse(
                            c.Id,
                            c.Name,
                            c.Description,
                            c.Ammount
                        )).ToList()
                    )
                );

                responseList.Add(response);
            }

            return ResultT<IReadOnlyList<GetPolicyResponse>>.Success(responseList);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Unexpected error while retrieving policies");
            return ResultT<IReadOnlyList<GetPolicyResponse>>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving policies.",
                Errortype.InternalServerError
            ));
        }
    }
}