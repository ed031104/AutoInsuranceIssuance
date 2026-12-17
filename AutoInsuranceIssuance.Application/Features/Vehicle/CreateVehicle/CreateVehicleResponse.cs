namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public record CreateVehicleResponse
(
    int Id,
    string Plate,
    string Brand,
    string Model,
    string Year,
    decimal CommercialValue
);