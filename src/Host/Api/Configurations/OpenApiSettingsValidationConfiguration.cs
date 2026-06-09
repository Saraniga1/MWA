using Api.Validators.AppSettingsValidators;

using Application.Models.AppSettings;

namespace Api.Configurations;

internal static class OpenApiSettingsValidationConfiguration
{
    public static IServiceCollection AddOpenApiSettingsValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(OpenApiSettings.SectionName)
            .Get<OpenApiSettings>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{OpenApiSettings.SectionName}' is missing");

        var validator = new OpenApiSettingsValidator();
        validator.ValidateAndThrow(settings);

        services.Configure<OpenApiSettings>(
            configuration.GetSection(OpenApiSettings.SectionName));

        return services;
    }
}
