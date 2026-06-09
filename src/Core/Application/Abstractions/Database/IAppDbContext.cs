using Domain.Entities.TestModule;

using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Application.Abstractions.Database;

public interface IAppDbContext
{
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    DatabaseFacade Database { get; }

    DbSet<Test> Tests { get; }
}
