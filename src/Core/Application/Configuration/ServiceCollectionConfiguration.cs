using Application.Abstractions.Services.TestModule;
using Application.Services.TestModule;

using Microsoft.Extensions.DependencyInjection;

namespace Application.Configuration;

internal static class ServiceCollectionConfiguration
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ITestService, TestService>();

        return services;
    }
}
