using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

public sealed class PolicyCustomerService(
    IGenericRespository<Domain.Entities.Customer> repositoryCustomer
)
{
    public async Task<ResultT<Domain.Entities.Customer>> GetCustomerAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        var customer = await repositoryCustomer.GetAsync(
            c => c.Id == customerId && c.IsActive,
            cancellationToken
        );

        if (customer is null)
        {
            return ResultT<Domain.Entities.Customer>.Failure(new Error(
                ErrorCode.CustomerNotFound,
                $"Customer with ID {customerId} not found.",
                Errortype.NotFound));
        }

        return ResultT<Domain.Entities.Customer>.Success(customer);
    }
}
