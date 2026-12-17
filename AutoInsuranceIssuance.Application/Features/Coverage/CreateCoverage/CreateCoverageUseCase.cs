using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Coverage.CreateCoverage;

public sealed class CreateCoverageUseCase(IGenericRespository<Domain.Entities.Coverage> coverageRepository)
{
    public async Task<ResultT<CreateCoverageResponse>> ExecuteAsync(
        CreateCoverageRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Name, nameof(request.Name));
            ArgumentNullException.ThrowIfNull(request.Description, nameof(request.Description));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Ammount, nameof(request.Ammount));
            
            var coverage = new Domain.Entities.Coverage(
                request.Name,
                request.Description,
                request.Ammount
            );

            await coverageRepository.CreateAsync(coverage, cancellationToken);

            return ResultT<CreateCoverageResponse>.Success(new CreateCoverageResponse(
                coverage.Id,
                coverage.Name,
                coverage.Description,
                coverage.Ammount
            ));
        }
        catch (ArgumentNullException ex)
        {
            return ResultT<CreateCoverageResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' cannot be null.",
                Errortype.Validation
            ));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<CreateCoverageResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return ResultT<CreateCoverageResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while creating the coverage.",
                Errortype.InternalServerError
            ));
        }
    }
}
