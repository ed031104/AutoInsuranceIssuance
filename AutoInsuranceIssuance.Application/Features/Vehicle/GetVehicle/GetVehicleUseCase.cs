using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicle;

public class GetVehicleUseCase(IGenericRespository<Domain.Entities.Vehicle> _vehicleRepository)
{
    public async Task<ResultT<GetVehicleResponse>> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var vehicle = await _vehicleRepository.GetAsync(v => v.Id == id && v.IsActive, cancellationToken);
            if (vehicle is null)
            {
                return ResultT<GetVehicleResponse>.Failure(new Error(
                    ErrorCode.VehicleNotFound,
                    $"Vehicle with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            return ResultT<GetVehicleResponse>.Success(new GetVehicleResponse(
                vehicle.Id,
                vehicle.Plate,
                vehicle.Brand,
                vehicle.Model,
                vehicle.Year,
                vehicle.CommercialValue
            ));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<GetVehicleResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception e)
        {
            return ResultT<GetVehicleResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the vehicle.",
                Errortype.InternalServerError
            ));
        }
    }
}