using AutoInsuranceIssuance.Application.Features.Coverage.CreateCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.DeleteCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.GetCoverage;
using AutoInsuranceIssuance.Application.Features.Coverage.GetCoverages;
using AutoInsuranceIssuance.Application.Features.Customer.CreateCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.DeleteCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.GetCustomer;
using AutoInsuranceIssuance.Application.Features.Customer.GetCustomers;
using AutoInsuranceIssuance.Application.Features.Policies.CancelPolicy;
using AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy;
using AutoInsuranceIssuance.Application.Features.Policies.CreatePolicy.Services;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicies;
using AutoInsuranceIssuance.Application.Features.Policies.GetPolicy;
using AutoInsuranceIssuance.Application.Features.Vehicle.CreateVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.DeleteVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicle;
using AutoInsuranceIssuance.Application.Features.Vehicle.GetVehicles;
using Microsoft.Extensions.DependencyInjection;

namespace AutoInsuranceIssuance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CancelPolicyUseCase>();
        services.AddScoped<GetPolicyUseCase>();
        services.AddScoped<GetPoliciesResponse>();
        services.AddScoped<PolicyCustomerService>();
        services.AddScoped<PolicyVehicleService>();
        services.AddScoped<PolicyCoverageService>();
        services.AddScoped<PolicyIssuanceService>();
        services.AddScoped<CreatePolicyUseCase>();

        services.AddScoped<CreateCoverageUseCase>();
        services.AddScoped<GetCoverageUseCase>();
        services.AddScoped<GetCoveragesUseCase>();
        services.AddScoped<DeleteCoverageUseCase>();

        services.AddScoped<CreateCustomerUseCase>();
        services.AddScoped<GetCustomerUseCase>();
        services.AddScoped<GetCustomersUseCase>();
        services.AddScoped<DeleteCustomerUseCase>();

        services.AddScoped<CreateVehicleUseCase>();
        services.AddScoped<GetVehicleUseCase>();
        services.AddScoped<GetVehicles>();
        services.AddScoped<DeleteVehicleUseCase>();

        return services;
    }
}