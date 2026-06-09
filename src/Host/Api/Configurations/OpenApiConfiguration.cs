using Application.Models.AppSettings;

using Microsoft.OpenApi;

namespace Api.Configurations;

internal static class OpenApiConfiguration
{
    public static IServiceCollection AddOpenApiConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(OpenApiSettings.SectionName)
            .Get<OpenApiSettings>();

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Servers ??= new List<OpenApiServer>();
                document.Servers.Clear();

                if (settings?.Servers is { Length: > 0 })
                {
                    foreach (var server in settings.Servers)
                    {
                        if (!string.IsNullOrWhiteSpace(server))
                        {
                            document.Servers.Add(new OpenApiServer
                            {
                                Url = server
                            });
                        }
                    }
                }

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseOpenApiConfiguration(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        return app;
    }
}
