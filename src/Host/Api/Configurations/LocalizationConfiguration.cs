using System.Globalization;

using Api.Services;

using Application.Abstractions.Localization;

using Microsoft.AspNetCore.Localization;

namespace Api.Configurations;

internal static class LocalizationConfiguration
{
    public static IServiceCollection AddLocalizationConfiguration(this IServiceCollection services)
    {
        services.AddLocalization();

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[]
            {
                new CultureInfo("en"),
                new CultureInfo("ta"),
                new CultureInfo("id")
            };

            options.DefaultRequestCulture = new RequestCulture("en");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
        });

        services.AddScoped<ILocalizationService, LocalizationService>();
        return services;
    }

    public static IApplicationBuilder UseLocalizationConfiguration(this WebApplication app)
    {
        app.UseRequestLocalization();

        return app;
    }
}
