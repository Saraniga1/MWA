using Application.Abstractions.Helpers;
using Application.Models.AppSettings;

using Infrastructure.Persistence.Database;
using Infrastructure.Persistence.Interceptors;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Configurations;

public static class DatabaseConfiguration
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext();
        return services;
    }

    public static IServiceCollection AddDbContext(this IServiceCollection services)
    {
        services.AddSingleton<AuditableEntitySaveChangesInterceptor>(sp =>
            new AuditableEntitySaveChangesInterceptor(sp.GetRequiredService<IDateTimeProvider>()));

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<ConnectionStringsSettings>>()
                .Value;

            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntitySaveChangesInterceptor>());
            options.UseNpgsql(
                settings.Postgresql,
                x => x.MigrationsHistoryTable("__EFMigrationsHistory", DatabaseSchemas.DefaultSchema));
        });

        services.AddScoped<IAppDbContext, AppDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
