namespace AutoInsuranceIssuance.Application.Features.Coverage.CreateCoverage;

public record CreateCoverageResponse(
    int Id,
    string Name,
    string Description,
    decimal Ammount
);
