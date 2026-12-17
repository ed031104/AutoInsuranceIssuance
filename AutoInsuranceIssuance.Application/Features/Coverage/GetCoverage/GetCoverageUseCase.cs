using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Coverage.GetCoverage;

public sealed class GetCoverageUseCase(IGenericRespository<Domain.Entities.Coverage> coverageRepository)
{
    public async Task<ResultT<GetCoverageResponse>> ExecuteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var coverage = await coverageRepository.GetAsync(c => c.Id == id && c.IsActive, cancellationToken);
            if (coverage is null)
            {
                return ResultT<GetCoverageResponse>.Failure(new Error(
                    ErrorCode.CoverageNotFound,
                    $"Coverage with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            return ResultT<GetCoverageResponse>.Success(new GetCoverageResponse(
                coverage.Id,
                coverage.Name,
                coverage.Description,
                coverage.Ammount
            ));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<GetCoverageResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return ResultT<GetCoverageResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the coverage.",
                Errortype.InternalServerError
            ));
        }
    }
}
