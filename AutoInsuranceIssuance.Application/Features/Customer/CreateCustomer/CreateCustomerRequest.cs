namespace AutoInsuranceIssuance.Application.Features.Customer.CreateCustomer;

public record CreateCustomerRequest(
    string Name,
    string Identification,
    string Email
);
