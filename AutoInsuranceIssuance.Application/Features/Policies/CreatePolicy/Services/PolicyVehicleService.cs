using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

public sealed class PolicyVehicleService(
    IGenericRespository<Domain.Entities.Vehicle> repositoryVehicle
)
{
    public async Task<ResultT<Domain.Entities.Vehicle>> ResolveOrCreateVehicleAsync(
        Vehicle vehicleRequest,
        CancellationToken cancellationToken)
    {
        if(vehicleRequest.Year.Length != 4 || !int.TryParse(vehicleRequest.Year, out _))
        {
            return ResultT<Domain.Entities.Vehicle>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property 'Year' must be a valid four-digit year.",
                Errortype.Validation));
        }
        
        var vehicle = await repositoryVehicle.GetAsync(
            v => vehicleRequest.Plate.Equals(v.Plate),
            cancellationToken
        ) ?? await repositoryVehicle.CreateAsync(
            new Domain.Entities.Vehicle(
                vehicleRequest.Plate,
                vehicleRequest.Brand,
                vehicleRequest.Model,
                vehicleRequest.Year,
                vehicleRequest.CommercialValue,
                true),
            cancellationToken
        );

        if (vehicle is null)
        {
            return ResultT<Domain.Entities.Vehicle>.Failure(new Error(
                ErrorCode.VehicleNotFound,
                $"Vehicle with plate {vehicleRequest.Plate} not found.",
                Errortype.NotFound));
        }

        return ResultT<Domain.Entities.Vehicle>.Success(vehicle);
    }
}
