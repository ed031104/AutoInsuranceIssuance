using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Domain.Entities;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy;

public sealed class CreatePolicyUseCase(
    IPolicyRepository _repositoryPolicy,
    IGenericRespository<Domain.Entities.Vehicle> _genericRepository,
    IGenericRespository<Domain.Entities.Customer> _repositoryCustomer,
    IGenericRespository<Domain.Entities.Coverage> _repositoryCoverage
)
{
    public async Task<ResultT<CreatePolicyResponse>> ExecuteAsync(CreatePolicyRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            ArgumentNullException.ThrowIfNull(request.vehicle, nameof(request));
            ArgumentNullException.ThrowIfNull(request.vehicle.Plate, nameof(request));
            ArgumentNullException.ThrowIfNull(request.vehicle.Year, nameof(request));
            ArgumentNullException.ThrowIfNull(request.vehicle.Model, nameof(request));
            ArgumentNullException.ThrowIfNull(request.vehicle.CommercialValue, nameof(request));
            ArgumentNullException.ThrowIfNull(request.customerId, nameof(request));
            ArgumentNullException.ThrowIfNull(request.coverageIds, nameof(request));

            var customer = await _repositoryCustomer.GetAsync(c => c.Id == request.customerId
                , cancellationToken
            );
            if (customer is null)
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.CustomerNotFound,
                    $"Customer with ID {request.customerId} not found.",
                    Errortype.NotFound));
            }

            var vehicle = await _genericRepository.GetAsync(
                v => request.vehicle.Plate.Equals(v.Plate, StringComparison.OrdinalIgnoreCase)
                , cancellationToken
            ) ?? await _genericRepository.CreateAsync(
                new Domain.Entities.Vehicle(
                    request.vehicle.Plate,
                    request.vehicle.Model,
                    request.vehicle.Year,
                    request.vehicle.CommercialValue,
                    true),
                cancellationToken
            );

            if (vehicle is null)
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.VehicleNotFound,
                    $"Vehicle with plate {request.vehicle.Plate} not found.",
                    Errortype.NotFound));
            }

            var coverages = await _repositoryCoverage.GetAll(c =>
                    request.coverageIds.Contains(c.Id),
                cancellationToken
            );

            var missingCoverageIds = request.coverageIds.Except(coverages.Select(c => c.Id)).ToList();
            if (missingCoverageIds.Any())
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.CoverageNotFound,
                    $"Coverage with ID [{string.Join(", ", missingCoverageIds)}] not found.",
                    Errortype.NotFound));
            }

            if (!coverages.Any())
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.CoverageNotFound,
                    $"Coverage with ID [{string.Join(",", request.coverageIds)}] not found.",
                    Errortype.NotFound));
            }

            string numberPolicy = await _repositoryPolicy.GeneratePolicyNumberAsync(cancellationToken);
            var existingPolicy = await _repositoryPolicy.GetPolicy(numberPolicy, cancellationToken);
            if (existingPolicy is not null)
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.PolicyDuplicate,
                    $"Policy with number {numberPolicy} already exists.",
                    Errortype.Conflict));
            }

            var policy = Policy.Create(
                number: numberPolicy,
                customer: customer,
                vehicle: vehicle,
                dateOfIssue: DateTime.Now,
                sumInsured: request.sumInsured,
                isActive: true
            );
            policy.CalculateTotalPremium(coverages);

            var createdPolicy = await _repositoryPolicy.CreatePolicy(policy, cancellationToken);
            if (createdPolicy is null)
            {
                return ResultT<CreatePolicyResponse>.Failure(new Error(
                    ErrorCode.PolicyCreationFailed,
                    "Failed to create policy.",
                    Errortype.BusinessRule));
            }

            var response = new CreatePolicyResponse(
                createdPolicy.Id,
                createdPolicy.Number,
                createdPolicy.CustomerId,
                createdPolicy?.Customer?.Name,
                createdPolicy.VehicleId,
                createdPolicy.Vehicle?.Plate,
                createdPolicy.TotalPremium
            );

            return ResultT<CreatePolicyResponse>.Success(response);
        }
        catch (ArgumentNullException ex)
        {
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' cannot be null.",
                Errortype.Validation));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.InvalidInput,
                $"The property '{ex.ParamName}' must be greater than zero.",
                Errortype.Validation));
        }
        catch (InvalidOperationException ex)
        {
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.BusinessRuleViolation,
                ex.Message,
                Errortype.BusinessRule));
        }
        catch (Exception e)
        {
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                $"An error occurred while creating the policy: {e.Message}",
                Errortype.InternalServerError));
        }
    }
}