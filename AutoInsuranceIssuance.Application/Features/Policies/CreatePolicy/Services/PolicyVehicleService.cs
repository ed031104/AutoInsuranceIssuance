using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

public sealed class PolicyVehicleService(
    IGenericRespository<Domain.Entities.Vehicle> repositoryVehicle
)
{
    public async Task<ResultT<Domain.Entities.Vehicle>> ResolveOrBuildVehicleAsync(
        Vehicle vehicleRequest,
        CancellationToken cancellationToken)
    {
        if (vehicleRequest.Year.Length != 4 || !int.TryParse(vehicleRequest.Year, out _))
        {
            return ResultT<Domain.Entities.Vehicle>.Failure(new Error(
                ErrorCode.InvalidInput,
                "The property 'Year' must be a valid four-digit year.",
                Errortype.Validation));
        }

        if (vehicleRequest.CommercialValue <= 0)
        {
            return ResultT<Domain.Entities.Vehicle>.Failure(new Error(
                ErrorCode.InvalidInput,
                "The property 'CommercialValue' must be greater than zero.",
                Errortype.Validation));
        }

        var existingVehicle = await repositoryVehicle.GetAsync(
            v => vehicleRequest.Plate.Equals(v.Plate),
            cancellationToken
        );

        var vehicle = existingVehicle ?? new Domain.Entities.Vehicle(
            vehicleRequest.Plate,
            vehicleRequest.Brand,
            vehicleRequest.Model,
            vehicleRequest.Year,
            vehicleRequest.CommercialValue,
            true);

        return ResultT<Domain.Entities.Vehicle>.Success(vehicle);
    }
}
