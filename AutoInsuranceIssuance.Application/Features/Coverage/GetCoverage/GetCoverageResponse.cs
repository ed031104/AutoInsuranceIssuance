namespace AutoInsuranceIssuance.Application.Features.Coverage.GetCoverage;

public record GetCoverageResponse(
    int Id,
    string Name,
    string Description,
    decimal Ammount
);
