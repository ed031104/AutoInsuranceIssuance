using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.DeleteVehicle;

public sealed class DeleteVehicleUseCase(
    IGenericRespository<Domain.Entities.Vehicle> _vehicleRepository,
    IGenericRespository<Domain.Entities.Policy> _policyRepository)
{
    public async Task<Result> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var vehicle = await _vehicleRepository.GetAsync(v => v.Id == id && v.IsActive, cancellationToken);
            if (vehicle is null)
            {
                return Result.Failure(new Error(
                    ErrorCode.VehicleNotFound,
                    $"Vehicle with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            var relatedPolicy = await _policyRepository.GetAsync(p => p.VehicleId == id, cancellationToken);
            if (relatedPolicy is not null)
            {
                return Result.Failure(new Error(
                    ErrorCode.VehicleHasPolicies,
                    $"Vehicle with ID '{id}' cannot be deleted because it has associated policies.",
                    Errortype.Conflict
                ));
            }

            await _vehicleRepository.DeleteAsync(vehicle, cancellationToken);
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
        catch (Exception e)
        {
            return Result.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while deleting the vehicle.",
                Errortype.InternalServerError
            ));
        }
    }
}