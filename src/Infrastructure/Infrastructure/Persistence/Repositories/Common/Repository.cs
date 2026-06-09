using System.Linq.Expressions;

using Application.Abstractions.Repositories.Common;
using Application.Common.Models.Pagination.Keyset;
using Application.Common.Models.QueryModels;

using Domain.Abstractions.Models;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Common;

public class Repository<TEntity>(IAppDbContext context, ILocalizationService _localizer) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    protected IAppDbContext Context { get; } = context;

    protected readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

    public async Task<TEntity> AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        var result = await _dbSet.AddAsync(entity, cancellationToken);
        return result.Entity;
    }

    public Task<TEntity> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        var result = _dbSet.Update(entity);
        return Task.FromResult(result.Entity);
    }

    public Task DeleteAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        return await query
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<TEntity?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<TEntity?> GetAsync(
        Guid id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (include is not null)
        {
            query = include(query);
        }

        return await query
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    }

    public async Task<TEntity?> GetTrackedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FindAsync([id], cancellationToken);
    }

    public async Task<TEntity?> GetTrackedAsync(
        Guid id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet;

        if (include is not null)
        {
            query = include(query);
        }

        return await query
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    }

    public async Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        return await query
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TEntity>> GetAllAsync(
        QueryOptions<TEntity>? options = null,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyOptions(options);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<OffsetPaginatedResult<TEntity>> GetAllAsync(
        OffsetPaginationParam pagination,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter != null)
            query = query.Where(filter);

        orderBy = BuildOrderBy(orderBy);

        return await query.ToOffsetPaginatedResultAsync(
            pagination,
            orderBy,
            _localizer,
            cancellationToken);
    }

    public async Task<OffsetPaginatedResult<TDto>> GetAllAsync<TDto>(
        OffsetPaginationParam pagination,
        Expression<Func<TEntity, TDto>> selector,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter != null)
            query = query.Where(filter);

        orderBy = BuildOrderBy(orderBy);

        return await query.ToOffsetPaginatedResultAsync(
            pagination,
            orderBy,
            selector,
            _localizer,
            cancellationToken);
    }

    public async Task<KeysetPaginatedResult<TDto>> GetAllAsync<TDto, TKey>(
        KeysetPaginationParam pagination,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<TEntity, TDto>> selector,
        bool descending = false,
        CancellationToken cancellationToken = default)
        where TKey : IComparable<TKey>
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        var result = await query.ToKeysetPaginatedResultAsync(
            pagination,
            keySelector,
            selector,
            _localizer,
            descending,
            cancellationToken);

        return result;
    }

    public async Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter != null)
            query = query.Where(filter);

        return await query.CountAsync(cancellationToken);
    }

    private static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> BuildOrderBy(
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy)
    {
        orderBy ??= q => q
         .OrderByDescending(e => ((IEntity)e).CreatedAt)
         .ThenByDescending(e => ((IEntity)e).Id);

        return orderBy;
    }

    private IQueryable<TEntity> ApplyOptions(
        QueryOptions<TEntity>? options)
    {
        IQueryable<TEntity> query = _dbSet;

        if (options?.AsNoTracking ?? true)
            query = query.AsNoTracking();

        if (options?.Filter != null)
            query = query.Where(options.Filter);

        if (options?.Include != null)
            query = options.Include(query);

        if (options?.OrderBy != null)
            query = options.OrderBy(query);
        else
            query = query
                .OrderByDescending(e => e.CreatedAt)
                .ThenByDescending(e => e.Id);

        return query;
    }
}
