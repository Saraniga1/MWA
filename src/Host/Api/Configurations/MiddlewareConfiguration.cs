using Api.Middlewares;

namespace Api.Configurations;

internal static class MiddlewareConfiguration
{
    public static IApplicationBuilder UseApiMiddleware(this WebApplication app)
    {
        app.UseApiErrorHandling();

        app.UseHttpsRedirection();

        app.UseLocalizationConfiguration();

        app.UseCorsConfiguration();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseOpenApiConfiguration();
        app.UseScalarConfiguration();

        app.MapControllers();

        return app;
    }
}
