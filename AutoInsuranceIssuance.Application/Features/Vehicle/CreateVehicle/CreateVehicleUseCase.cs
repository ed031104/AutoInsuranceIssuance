using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public sealed class CreateVehicleUseCase(IGenericRespository<Domain.Entities.Vehicle> vehicleRepository)
{
    public async Task<ResultT<CreateVehicleResponse>> ExecuteAsync(CreateVehicleRequest request)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(request.Plate, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Brand, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Model, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Year, nameof(request));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.CommercialValue, nameof(request));
            if(request.Year.Length != 4 || !int.TryParse(request.Year, out _))
            {
                return ResultT<CreateVehicleResponse>.Failure(new Error(
                    ErrorCode.InvalidInput,
                    $"The property 'Year' must be a valid four-digit year.",
                    Errortype.Validation
                ));
            }

            var existingVehicle = await vehicleRepository.GetAsync(v => request.Plate.Equals((v.Plate)));
            if (existingVehicle is not null)
            {
                return ResultT<CreateVehicleResponse>.Failure(new Error(
                    ErrorCode.DuplicateVehicle,
                    $"A vehicle with the plate '{request.Plate}' already exists.",
                    Errortype.Conflict
                ));
            }

            if (request.Year.Length > 4)
            {
                return ResultT<CreateVehicleResponse>.Failure(new Error(
                    ErrorCode.InvalidInput,
                    "The property 'Year' must be a string with a maximum length of 4 characters.",
                    Errortype.Validation
                ));
            }

            var vehicle = new Domain.Entities.Vehicle(
                request.Plate,
                request.Brand,
                request.Model,
                request.Year,
                request.CommercialValue
            );

            await vehicleRepository.CreateAsync(vehicle);

            return ResultT<CreateVehicleResponse>.Success(new CreateVehicleResponse(
                vehicle.Id,
                vehicle.Plate,
                vehicle.Brand,
                vehicle.Model,
                vehicle.Year,
                vehicle.CommercialValue
            ));
        }
        catch (ArgumentNullException ex)
        {
            return ResultT<CreateVehicleResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' cannot be null.",
                Errortype.Validation
            ));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<CreateVehicleResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception e)
        {
            return ResultT<CreateVehicleResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                $"An unexpected error occurred while creating the vehicle: {e.Message}",
                Errortype.InternalServerError
            ));
        }
    }
}