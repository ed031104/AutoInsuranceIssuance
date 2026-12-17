namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public record CreateVehicleRequest(
    string Plate,
    string Model,
    string Year,
    decimal CommercialValue
);