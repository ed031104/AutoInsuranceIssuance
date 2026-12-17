namespace AutoInsuranceIssuance.Application.Features.Customer.GetCustomer;

public record GetCustomerResponse(
    int Id,
    string Name,
    string Identification,
    string Email
);
