using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Infrastructure.Options;
using AutoInsuranceIssuance.Infrastructure.Persistence.Context;
using AutoInsuranceIssuance.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AutoInsuranceIssuance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContextFactory<AutoInsuranceIssuanceDbContext>((provider, options) =>
        {
            var configuration = provider.GetRequiredService<IOptions<ConnectionStrings>>()
                .Value.DefaultConnection;
            options.UseSqlServer(configuration);
        });

        services.AddTransient(typeof(IGenericRespository<>), typeof(IGenericRespository<>));
        services.AddScoped<IPolicyRepository, PolicyRepository>();

        return services;
    }
}