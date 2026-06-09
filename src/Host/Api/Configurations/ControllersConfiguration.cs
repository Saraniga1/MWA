using Api.Filters;

namespace Api.Configurations;

internal static class ControllersConfiguration
{
    public static IServiceCollection AddControllersConfiguration(this IServiceCollection services)
    {
        services.AddScoped<ValidationFilter>();

        services.AddControllers(options =>
        {
            options.Filters.Add<ApiResponseResultFilter>();

            options.Filters.AddService<ValidationFilter>();
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        return services;
    }
}
