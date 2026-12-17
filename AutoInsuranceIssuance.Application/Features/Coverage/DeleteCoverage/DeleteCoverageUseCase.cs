using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Coverage.DeleteCoverage;

public sealed class DeleteCoverageUseCase(
    IGenericRespository<Domain.Entities.Coverage> coverageRepository,
    IGenericRespository<Domain.Entities.Policy> policyRepository)
{
    public async Task<Result> ExecuteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var coverage = await coverageRepository.GetAsync(c => c.Id == id && c.IsActive, cancellationToken);
            if (coverage is null)
            {
                return Result.Failure(new Error(
                    ErrorCode.CoverageNotFound,
                    $"Coverage with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            var relatedPolicy = await policyRepository.GetAsync(
                p => p.Coverages.Any(c => c.Id == id),
                cancellationToken);
            if (relatedPolicy is not null)
            {
                return Result.Failure(new Error(
                    ErrorCode.CoverageHasPolicies,
                    $"Coverage with ID '{id}' cannot be deleted because it is associated with existing policies.",
                    Errortype.Conflict
                ));
            }

            await coverageRepository.DeleteAsync(coverage, cancellationToken);
            return Result.Success();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return Result.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while deleting the coverage.",
                Errortype.InternalServerError
            ));
        }
    }
}
