using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;
using Microsoft.Extensions.Logging;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy;

public sealed class CreatePolicyUseCase(
    PolicyCustomerService _customerService,
    PolicyVehicleService _vehicleService,
    PolicyCoverageService _coverageService,
    PolicyIssuanceService _issuanceService,
    ILogger<CreatePolicyUseCase> _logger
)
{
    public async Task<ResultT<CreatePolicyResponse>> ExecuteAsync(
        CreatePolicyRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            ValidateRequest(request);

            var customerResult = await _customerService.GetCustomerAsync(request.customerId, cancellationToken);
            if (!customerResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(customerResult.Error!);

            var coveragesResult = await _coverageService.ResolveCoveragesAsync(request.coverageIds, cancellationToken);
            if (!coveragesResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(coveragesResult.Error!);

            var vehicleResult = await _vehicleService.ResolveOrBuildVehicleAsync(request.vehicle, cancellationToken);
            if (!vehicleResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(vehicleResult.Error!);

            var policyResult = await _issuanceService.IssuePolicyAsync(
                customerResult.Value!,
                vehicleResult.Value!,
                coveragesResult.Value!,
                request.sumInsured,
                cancellationToken);
            if (!policyResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(policyResult.Error!);

            var createdPolicy = policyResult.Value!;
            var response = new CreatePolicyResponse(
                createdPolicy.Id,
                createdPolicy.Number,
                createdPolicy.CustomerId,
                createdPolicy.Customer?.Name,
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
            _logger.LogError(e, "Unexpected error while creating policy for customer {CustomerId}", request?.customerId);
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                "An unexpected error occurred while creating the policy.",
                Errortype.InternalServerError));
        }
    }

    private static void ValidateRequest(CreatePolicyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle, nameof(request.vehicle));
        ArgumentNullException.ThrowIfNull(request.vehicle.Plate, nameof(request.vehicle.Plate));
        ArgumentNullException.ThrowIfNull(request.vehicle.Brand, nameof(request.vehicle.Brand));
        ArgumentNullException.ThrowIfNull(request.vehicle.Year, nameof(request.vehicle.Year));
        ArgumentNullException.ThrowIfNull(request.vehicle.Model, nameof(request.vehicle.Model));
        ArgumentNullException.ThrowIfNull(request.coverageIds, nameof(request.coverageIds));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.customerId, nameof(request.customerId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.vehicle.CommercialValue, nameof(request.vehicle.CommercialValue));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.sumInsured, nameof(request.sumInsured));
    }
}