using Api.Validators.AppSettingsValidators;

using Application.Models.AppSettings;

namespace Api.Configurations.DatabaseModule;

internal static class ConnectionStringValidationConfiguration
{
    public static IServiceCollection AddConnectionStringValidation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(ConnectionStringsSettings.SectionName)
            .Get<ConnectionStringsSettings>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{ConnectionStringsSettings.SectionName}' is missing");

        var validator = new ConnectionStringsSettingsValidator();
        validator.ValidateAndThrow(settings);

        services.Configure<ConnectionStringsSettings>(
            configuration.GetSection(ConnectionStringsSettings.SectionName));

        return services;
    }
}
