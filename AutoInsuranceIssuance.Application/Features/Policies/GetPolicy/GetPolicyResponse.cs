namespace AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;

public record GetPolicyResponse(
    int PolicyId,
    string PolicyNumber,
    string PolicyHolderName,
    string PolicyHolderIdentificationNumber,
    DateTime StartDate,
    DetailsPolicyResponse Details
);

public record DetailsPolicyResponse(
    decimal PremiumAmount,
    decimal SumInsured,
    bool IsActive,
    VehicleResponse Vehicle,
    List<CoverageResponse> Coverages
);

public record CoverageResponse(
     int Id ,
     string Name,
     string Description,
     decimal Ammount
);

public record VehicleResponse(
    string Brand,
    string Model,
    string Year,
    string Plate,
    decimal CommercialValue
);