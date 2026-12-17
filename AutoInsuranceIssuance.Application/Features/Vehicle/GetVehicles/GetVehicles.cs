using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicle;

namespace AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicles;

public class GetVehicles(IGenericRespository<Domain.Entities.Vehicle> _vehicleRepository)
{
    public async Task<ResultT<IEnumerable<GetVehicleResponse>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        try
        {
            var vehicles = await _vehicleRepository.GetAll(v => v.IsActive, cancellationToken);

            if (!vehicles.Any())
            {
                return ResultT<IEnumerable<GetVehicleResponse>>.Failure(new Error(
                    ErrorCode.VehicleNotFound,
                    "No vehicles found.",
                    Errortype.NotFound
                ));
            }
            
            var vehicleResponses = vehicles.Select(vehicle => new GetVehicleResponse(
                vehicle.Id,
                vehicle.Plate,
                vehicle.Brand,
                vehicle.Model,
                vehicle.Year,
                vehicle.CommercialValue
            ));

            return ResultT<IEnumerable<GetVehicleResponse>>.Success(vehicleResponses);
        }
        catch (Exception e)
        {
            return ResultT<IEnumerable<GetVehicleResponse>>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the vehicles.",
                Errortype.InternalServerError
            ));
        }
    }
}