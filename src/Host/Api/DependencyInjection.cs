using Api.Configurations;
using Api.Configurations.AuthModule;

namespace Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.AddFluentValidationConfiguration();

        services.AddAppSettingsValidation(configuration, environment);

        services.AddJwtAuthentication();

        services.AddLocalizationConfiguration();

        services.AddApiVersioningConfiguration();

        services.AddOpenApiConfiguration(configuration);

        services.AddCorsConfiguration(configuration);

        services.AddControllersConfiguration();

        services.AddServices();

        return services;
    }

    public static IApplicationBuilder UseApi(
        this WebApplication app)
    {
        app.UseApiMiddleware();

        return app;
    }
}
