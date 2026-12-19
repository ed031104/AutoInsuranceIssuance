using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;

namespace AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;

public sealed class GetPolicyUseCase(IPolicyRepository _policyRepository)
{
    public async Task<ResultT<GetPolicyResponse>> ExecuteAsync(int id,
        CancellationToken cancellationToken)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var policy = await _policyRepository.GetPolicy(id, cancellationToken);

            if (policy is null)
            {
                return ResultT<GetPolicyResponse>.Failure(new Error(
                    ErrorCode.PolicyNotFound,
                    $"Policy with id {id} was not found.",
                    Errortype.NotFound
                ));
            }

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


            return ResultT<GetPolicyResponse>.Success(response);
        }
        catch (ArgumentOutOfRangeException)
        {
            return ResultT<GetPolicyResponse>.Failure(new Error(
                ErrorCode.InvalidPolicyId,
                $"The property '{nameof(id)}' must be greater than zero.",
                Errortype.BadRequest
            ));
        }
        catch (Exception)
        {
            return ResultT<GetPolicyResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the policy.",
                Errortype.InternalServerError
            ));
        }
    }
}