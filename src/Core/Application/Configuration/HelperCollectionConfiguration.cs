using Microsoft.Extensions.DependencyInjection;

namespace Application.Configuration;

internal static class HelperCollectionConfiguration
{
    public static IServiceCollection AddHelpers(this IServiceCollection services)
    {
        return services;
    }
}
