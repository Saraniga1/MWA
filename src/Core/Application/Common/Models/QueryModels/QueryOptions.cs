namespace Application.Common.Models.QueryModels;

public class QueryOptions<TEntity>
{
    public Expression<Func<TEntity, bool>>? Filter { get; init; }

    public Func<IQueryable<TEntity>, IQueryable<TEntity>>? Include { get; init; }

    public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? OrderBy { get; init; }

    public bool AsNoTracking { get; init; } = true;
}
