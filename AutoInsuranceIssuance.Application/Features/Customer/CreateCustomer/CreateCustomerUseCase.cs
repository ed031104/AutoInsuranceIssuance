using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Customer.CreateCustomer;

public sealed class CreateCustomerUseCase(IGenericRespository<Domain.Entities.Customer> customerRepository)
{
    public async Task<ResultT<CreateCustomerResponse>> ExecuteAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            ArgumentNullException.ThrowIfNull(request.Name, nameof(request.Name));
            ArgumentNullException.ThrowIfNull(request.Identification, nameof(request.Identification));
            ArgumentNullException.ThrowIfNull(request.Email, nameof(request.Email));

            var existingCustomer =
                await customerRepository.GetAsync(c => c.Identification == request.Identification, cancellationToken);

            if (existingCustomer is not null)
            {
                return ResultT<CreateCustomerResponse>.Failure(new Error(
                    ErrorCode.CustomerAlreadyExists,
                    $"Customer with identification '{request.Identification}' already exists.",
                    Errortype.Conflict
                ));
            }

            var customer = new Domain.Entities.Customer(
                0,
                request.Name,
                request.Identification,
                request.Email
            );

            await customerRepository.CreateAsync(customer, cancellationToken);

            return ResultT<CreateCustomerResponse>.Success(new CreateCustomerResponse(
                customer.Id,
                customer.Name,
                customer.Identification,
                customer.Email
            ));
        }
        catch (ArgumentNullException ex)
        {
            return ResultT<CreateCustomerResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' cannot be null.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return ResultT<CreateCustomerResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while creating the customer.",
                Errortype.InternalServerError
            ));
        }
    }
}