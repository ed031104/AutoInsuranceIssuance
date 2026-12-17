using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Coverage.GetCoverage;

namespace AutoInsuranceIssuance.Application.Features.Coverage.GetCoverages;

public sealed class GetCoveragesUseCase(IGenericRespository<Domain.Entities.Coverage> coverageRepository)
{
    public async Task<ResultT<IEnumerable<GetCoverageResponse>>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var coverages = await coverageRepository.GetAll(coverage => coverage.IsActive, cancellationToken);

            if (!coverages.Any())
            {
                return ResultT<IEnumerable<GetCoverageResponse>>.Failure(new Error(
                    ErrorCode.CoverageNotFound,
                    "No coverages found.",
                    Errortype.NotFound
                ));
            }

            var coverageResponses = coverages.Select(coverage => new GetCoverageResponse(
                coverage.Id,
                coverage.Name,
                coverage.Description,
                coverage.Ammount
            ));

            return ResultT<IEnumerable<GetCoverageResponse>>.Success(coverageResponses);
        }
        catch (Exception)
        {
            return ResultT<IEnumerable<GetCoverageResponse>>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the coverages.",
                Errortype.InternalServerError
            ));
        }
    }
}
