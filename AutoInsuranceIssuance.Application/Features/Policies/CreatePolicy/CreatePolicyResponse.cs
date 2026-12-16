namespace AutoInsuranceIssuance.Application.Features.Policies;

public record CreatePolicyResponse
(
    int PolicyId,
    string PolicyNumber,
    int CustomerId,
    string CustomerName,
    int VehicleId,
    string VehiclePlate,
    decimal TotalPremium
);