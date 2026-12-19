using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Customer.GetCustomer;

namespace AutoInsuranceIssuance.Application.Features.Customer.GetCustomers;

public sealed class GetCustomersUseCase(IGenericRespository<Domain.Entities.Customer> customerRepository)
{
    public async Task<ResultT<IEnumerable<GetCustomerResponse>>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var customers = await customerRepository.GetAll(customer => customer.IsActive, cancellationToken);

            var customerResponses = customers.Select(customer => new GetCustomerResponse(
                customer.Id,
                customer.Name,
                customer.Identification,
                customer.Email
            )).ToList();

            return ResultT<IEnumerable<GetCustomerResponse>>.Success(customerResponses);
        }
        catch (Exception)
        {
            return ResultT<IEnumerable<GetCustomerResponse>>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the customers.",
                Errortype.InternalServerError
            ));
        }
    }
}
