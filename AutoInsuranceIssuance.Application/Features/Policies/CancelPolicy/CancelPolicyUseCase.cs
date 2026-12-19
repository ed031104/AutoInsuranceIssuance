using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using Microsoft.Extensions.Logging;

namespace AutoInsuranceIssuance.Application.Features.Policies.CancelPolicy;

public sealed class CancelPolicyUseCase(
    IPolicyRepository _repositoryPolicy,
    ILogger<CancelPolicyUseCase> _logger)
{
    public async Task<Result> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var policy = await _repositoryPolicy.GetPolicy(id, cancellationToken);
            if (policy is null)
            {
                return Result.Failure(new Error(
                    ErrorCode.PolicyNotFound,
                    $"Policy with ID '{id}' not found or already cancelled.",
                    Errortype.NotFound
                ));
            }

            await _repositoryPolicy.CancelPolicy(id, cancellationToken);
            return Result.Success();
        }
        catch (ArgumentOutOfRangeException)
        {
            return Result.Failure(new Error(
                ErrorCode.InvalidPolicyId,
                $"The property '{nameof(id)}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(new Error(
                ErrorCode.PolicyNotFound,
                ex.Message,
                Errortype.NotFound
            ));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Unexpected error while cancelling policy {PolicyId}", id);
            return Result.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while cancelling the policy.",
                Errortype.InternalServerError
            ));
        }
    }
}