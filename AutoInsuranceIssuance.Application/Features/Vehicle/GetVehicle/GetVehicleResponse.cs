namespace AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicle;

public record GetVehicleResponse
(
    int Id,
    string Plate,
    string Model,
    string Year,
    decimal CommercialValue
);