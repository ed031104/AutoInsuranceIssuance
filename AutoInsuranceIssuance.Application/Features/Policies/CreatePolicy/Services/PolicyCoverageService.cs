using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

public sealed class PolicyCoverageService(
    IGenericRespository<Domain.Entities.Coverage> repositoryCoverage
)
{
    public async Task<ResultT<IReadOnlyList<Domain.Entities.Coverage>>> ResolveCoveragesAsync(
        IEnumerable<int> coverageIds,
        CancellationToken cancellationToken)
    {
        var requestedIds = coverageIds.ToList();
        var coverages = (await repositoryCoverage.GetAll(
            c => requestedIds.Contains(c.Id),
            cancellationToken
        )).ToList();

        var missingCoverageIds = requestedIds.Except(coverages.Select(c => c.Id)).ToList();
        if (missingCoverageIds.Any())
        {
            return ResultT<IReadOnlyList<Domain.Entities.Coverage>>.Failure(new Error(
                ErrorCode.CoverageNotFound,
                $"Coverage with ID [{string.Join(", ", missingCoverageIds)}] not found.",
                Errortype.NotFound));
        }

        if (!coverages.Any())
        {
            return ResultT<IReadOnlyList<Domain.Entities.Coverage>>.Failure(new Error(
                ErrorCode.CoverageNotFound,
                $"Coverage with ID [{string.Join(",", requestedIds)}] not found.",
                Errortype.NotFound));
        }

        return ResultT<IReadOnlyList<Domain.Entities.Coverage>>.Success(coverages);
    }
}