namespace AutoInsuranceIssuance.Application.Features.Coverage.CreateCoverage;

public record CreateCoverageRequest(
    string Name,
    string Description,
    decimal Ammount
);
