using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;

namespace AutoInsuranceIssuance.Application.Features.Policies.GetPolicies;

public sealed class GetPoliciesUseCase(IPolicyRepository _policyRepository)
{
    public async Task<ResultT<IReadOnlyList<GetPolicyResponse>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        try
        {
            var policies = await _policyRepository.GetPolicies(cancellationToken);
            var responseList = new List<GetPolicyResponse>();

            if (!policies.Any())
            {
                return  ResultT<IReadOnlyList<GetPolicyResponse>>.Failure(new Error( 
                    ErrorCode.PolicyNotFound,
                    "No policies were found in the system.",
                    Errortype.NotFound
                ));
            }
            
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
            return ResultT<IReadOnlyList<GetPolicyResponse>>.Failure(new Error(
                ErrorCode.InternalServerError,
                $"An unexpected error occurred while retrieving policies: {e.Message}",
                Errortype.InternalServerError
            ));
        }
    }
}