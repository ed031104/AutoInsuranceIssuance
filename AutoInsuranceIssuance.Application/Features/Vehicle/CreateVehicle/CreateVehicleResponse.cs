namespace AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;

public record CreateVehicleResponse
(
    int Id,
    string Plate,
    string Model,
    string Year,
    decimal CommercialValue
);