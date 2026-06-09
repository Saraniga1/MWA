using Api.Services;

using Application.Abstractions.Helpers;

namespace Api.Configurations;

internal static class ServiceCollectionConfiguration
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }
}
