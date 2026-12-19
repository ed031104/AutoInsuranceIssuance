using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public sealed class CreateVehicleUseCase(IGenericRespository<Domain.Entities.Vehicle> vehicleRepository)
{
    public async Task<ResultT<CreateVehicleResponse>> ExecuteAsync(CreateVehicleRequest request)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Plate, nameof(request.Plate));
            ArgumentNullException.ThrowIfNull(request.Brand, nameof(request.Brand));
            ArgumentNullException.ThrowIfNull(request.Model, nameof(request.Model));
            ArgumentNullException.ThrowIfNull(request.Year, nameof(request.Year));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.CommercialValue, nameof(request.CommercialValue));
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
        catch (Exception)
        {
            return ResultT<CreateVehicleResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while creating the vehicle.",
                Errortype.InternalServerError
            ));
        }
    }
}