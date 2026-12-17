using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Coverage.DeleteCoverage;

public sealed class DeleteCoverageUseCase(IGenericRespository<Domain.Entities.Coverage> coverageRepository)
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
