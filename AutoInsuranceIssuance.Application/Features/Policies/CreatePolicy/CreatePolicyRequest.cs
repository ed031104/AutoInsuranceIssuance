namespace AutoInsuranceIssuance.Application.Features.Policies;

public record CreatePolicyRequest
(
    int customerId,
    Vehicle vehicle,
    IEnumerable<int> coverageIds,
    decimal sumInsured
);

public record Vehicle
(
    string Plate,
    string Brand,
    string Model,
    string Year,
    decimal CommercialValue
);