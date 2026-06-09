namespace Api.Middlewares;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ApiErrorMiddleware>();
    }
}
