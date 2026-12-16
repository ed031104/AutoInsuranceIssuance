using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Policies.CancelPolicy;

public sealed class CancelPolicyUseCase(IPolicyRepository _repositoryPolicy)
{
    public async Task<Result> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(id));
            var isCancelled = _repositoryPolicy.CancelPolicy(id, cancellationToken);
            return Result.Success();
        }
        catch (ArgumentOutOfRangeException e)
        {
            return Result.Failure(new Error(
                ErrorCode.InvalidPolicyId,
                $"Invalid policy ID: {e.Message}",
                Errortype.Validation
            ));
        }
        catch (Exception e)
        {
            return Result.Failure(new Error(
                ErrorCode.InternalServerError,
                $"An error occurred while cancelling the policy: {e.Message}",
                Errortype.InternalServerError
            ));
        }
    }
}