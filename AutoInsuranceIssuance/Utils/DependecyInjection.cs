using AutoInsuranceIssuance.Application;
using AutoInsuranceIssuance.Infrastructure;
using AutoInsuranceIssuance.Infrastructure.Options;

namespace AutoInsuranceIssuance.Utils;

public static class DependecyInjection
{
    public static IServiceCollection AddAutoInsuranceIssuance(
        this IServiceCollection services,
        WebApplicationBuilder builder
    )
    {
        services.AddOptions<ConnectionStrings>()
            .Bind(builder.Configuration.GetSection(ConnectionStrings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddInfrastructure();
        services.AddApplication();
        
        return services;
    }
}