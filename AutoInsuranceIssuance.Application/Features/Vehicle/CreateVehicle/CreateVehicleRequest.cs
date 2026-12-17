namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public record CreateVehicleRequest(
    string Plate,
    string Brand,
    string Model,
    string Year,
    decimal CommercialValue
);