using Domain.Abstractions.Models;

namespace Application.Abstractions.Repositories.Common;

public interface IRepository<TEntity>
    where TEntity : IEntity
{
    Task<TEntity> AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    Task<TEntity> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetAsync(
        Guid id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetTrackedAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetTrackedAsync(
        Guid id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetAllAsync(
         QueryOptions<TEntity>? options = null,
         CancellationToken cancellationToken = default);

    Task<OffsetPaginatedResult<TEntity>> GetAllAsync(
        OffsetPaginationParam pagination,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default);

    Task<OffsetPaginatedResult<TDto>> GetAllAsync<TDto>(
        OffsetPaginationParam pagination,
        Expression<Func<TEntity, TDto>> selector,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default);

    Task<KeysetPaginatedResult<TDto>> GetAllAsync<TDto, TKey>(
        KeysetPaginationParam pagination,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<TEntity, TDto>> selector,
        bool descending = false,
        CancellationToken cancellationToken = default)
        where TKey : IComparable<TKey>;

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);
}
