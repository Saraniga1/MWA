using Application.Abstractions.Repositories.TestModule;

using Infrastructure.Persistence.Repositories.TestModule;

using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Configurations;

internal static class PersistenceRepositoryCollectionConfiguration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ITestRepository, TestRepository>();

        return services;
    }
}
