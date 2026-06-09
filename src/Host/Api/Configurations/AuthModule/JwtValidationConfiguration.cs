using Api.Validators.AppSettingsValidators;

using Application.Models.AppSettings;

namespace Api.Configurations.AuthModule;

internal static class JwtValidationConfiguration
{
    public static IServiceCollection AddJwtValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{JwtSettings.SectionName}' is missing");

        var validator = new JwtSettingsValidator();
        validator.ValidateAndThrow(settings);

        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        return services;
    }
}
