using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;

namespace AutoInsuranceIssuance.Application.Features.Customer.DeleteCustomer;

public sealed class DeleteCustomerUseCase(
    IGenericRespository<Domain.Entities.Customer> customerRepository,
    IGenericRespository<Domain.Entities.Policy> policyRepository)
{
    public async Task<Result> ExecuteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
            var customer = await customerRepository.GetAsync(c => c.Id == id && c.IsActive, cancellationToken);
            if (customer is null)
            {
                return Result.Failure(new Error(
                    ErrorCode.CustomerNotFound,
                    $"Customer with ID '{id}' not found.",
                    Errortype.NotFound
                ));
            }

            var relatedPolicy = await policyRepository.GetAsync(p => p.CustomerId == id, cancellationToken);
            if (relatedPolicy is not null)
            {
                return Result.Failure(new Error(
                    ErrorCode.CustomerHasPolicies,
                    $"Customer with ID '{id}' cannot be deleted because it has associated policies.",
                    Errortype.Conflict
                ));
            }

            await customerRepository.DeleteAsync(customer, cancellationToken);
            return Result.Success();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation
            ));
        }
        catch (Exception)
        {
            return Result.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while deleting the customer.",
                Errortype.InternalServerError
            ));
        }
    }
}
