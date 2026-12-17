using AutoInsuranceIssuance.Application.Common;
using AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;

namespace AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy;

public sealed class CreatePolicyUseCase(
    PolicyCustomerService _customerService,
    PolicyVehicleService _vehicleService,
    PolicyCoverageService _coverageService,
    PolicyIssuanceService _issuanceService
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

            var vehicleResult = await _vehicleService.ResolveOrCreateVehicleAsync(request.vehicle, cancellationToken);
            if (!vehicleResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(vehicleResult.Error!);

            var coveragesResult = await _coverageService.ResolveCoveragesAsync(request.coverageIds, cancellationToken);
            if (!coveragesResult.IsSuccess)
                return ResultT<CreatePolicyResponse>.Failure(coveragesResult.Error!);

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
            return ResultT<CreatePolicyResponse>.Failure(new Error(
                ErrorCode.InternalServerError,
                $"An error occurred while creating the policy: {e.Message}",
                Errortype.InternalServerError));
        }
    }

    private static void ValidateRequest(CreatePolicyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle.Plate, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle.Brand, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle.Year, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle.Model, nameof(request));
        ArgumentNullException.ThrowIfNull(request.vehicle.CommercialValue, nameof(request));
        ArgumentNullException.ThrowIfNull(request.customerId, nameof(request));
        ArgumentNullException.ThrowIfNull(request.coverageIds, nameof(request));
    }
}