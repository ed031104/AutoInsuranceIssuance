namespace AutoInsuranceIssuance.Application.Features.Customer.CreateCustomer;

public record CreateCustomerResponse(
    int Id,
    string Name,
    string Identification,
    string Email
);
