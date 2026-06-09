using Api.Validators.AppSettingsValidators;

using Application.Models.AppSettings;

namespace Api.Configurations;

internal static class CorsSettingsValidationConfiguration
{
    public static IServiceCollection AddCorsSettingsValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(CorsSettings.SectionName)
            .Get<CorsSettings>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{CorsSettings.SectionName}' is missing");

        var validator = new CorsSettingsValidator();
        validator.ValidateAndThrow(settings);

        services.Configure<CorsSettings>(
            configuration.GetSection(CorsSettings.SectionName));

        return services;
    }
}
