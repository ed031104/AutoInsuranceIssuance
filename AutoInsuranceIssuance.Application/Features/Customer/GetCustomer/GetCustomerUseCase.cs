using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Customer.GetCustomer;

public sealed class GetCustomerUseCase(IGenericRespository<Domain.Entities.Customer> customerRepository)
{
    public async Task<ResultT<GetCustomerResponse>> ExecuteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var customer = await customerRepository.GetAsync(c => c.Id == id && c.IsActive, cancellationToken);
            if (customer is null)
            {
                return ResultT<GetCustomerResponse>.Failure(new Error(
                    ErrorCode.CustomerNotFound,
                    $"Customer with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            return ResultT<GetCustomerResponse>.Success(new GetCustomerResponse(
                customer.Id,
                customer.Name,
                customer.Identification,
                customer.Email
            ));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<GetCustomerResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return ResultT<GetCustomerResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while retrieving the customer.",
                Errortype.InternalServerError
            ));
        }
    }
}
