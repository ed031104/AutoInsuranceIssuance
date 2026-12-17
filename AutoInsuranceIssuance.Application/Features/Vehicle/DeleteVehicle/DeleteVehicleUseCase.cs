using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.DeleteVehicle;

public sealed class DeleteVehicleUseCase(IGenericRespository<Domain.Entities.Vehicle> _vehicleRepository)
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

            await _vehicleRepository.DeleteAsync(vehicle);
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