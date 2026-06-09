using Scalar.AspNetCore;

namespace Api.Configurations;

internal static class ScalarConfiguration
{
    public static WebApplication UseScalarConfiguration(this WebApplication app)
    {
        app.MapScalarApiReference(options => options.AddDocuments(["v1"]));

        return app;
    }
}
