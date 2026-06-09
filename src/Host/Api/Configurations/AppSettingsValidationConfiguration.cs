using Api.Configurations.AuthModule;
using Api.Configurations.DatabaseModule;

namespace Api.Configurations;

internal static class AppSettingsValidationConfiguration
{
    public static IServiceCollection AddAppSettingsValidation(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.AddConnectionStringValidation(configuration);

        services.AddJwtValidation(configuration);

        services.AddCorsSettingsValidation(configuration);

        services.AddOpenApiSettingsValidation(configuration);

        return services;
    }
}
