using Application.Helpers.Common;

using Domain.Abstractions.Models;

namespace Application.Extensions;

public static class IQueryableExtensions
{
    public static async Task<OffsetPaginatedResult<T>> ToOffsetPaginatedResultAsync<T>(
        this IQueryable<T> query,
        OffsetPaginationParam pagination,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
        ILocalizationService localizer,
        CancellationToken cancellationToken = default)
    {
        pagination.Validate(localizer);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await ApplyPaging(query, pagination, orderBy)
            .ToListAsync(cancellationToken);

        return OffsetPaginatedResult<T>.Create(
            pagination.PageNumber,
            pagination.PageSize,
            totalCount,
            items);
    }

    public static async Task<OffsetPaginatedResult<TDto>> ToOffsetPaginatedResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> query,
        OffsetPaginationParam pagination,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
        Expression<Func<TEntity, TDto>> selector,
        ILocalizationService localizer,
        CancellationToken cancellationToken = default)
    {
        pagination.Validate(localizer);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await ApplyPaging(query, pagination, orderBy)
            .Select(selector)
            .ToListAsync(cancellationToken);

        return OffsetPaginatedResult<TDto>.Create(
            pagination.PageNumber,
            pagination.PageSize,
            totalCount,
            items);
    }

    public static async Task<KeysetPaginatedResult<TDto>> ToKeysetPaginatedResultAsync<TEntity, TDto, TKey>(
        this IQueryable<TEntity> query,
        KeysetPaginationParam pagination,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<TEntity, TDto>> selector,
        ILocalizationService localizer,
        bool descending = false,
        CancellationToken cancellationToken = default)
        where TEntity : class, IEntity
        where TKey : IComparable<TKey>
    {
        pagination.Validate(localizer);

        if (pagination.HasAfter)
        {
            var (lastKey, lastId) = CursorHelper.DecodeComposite<TKey>(pagination.After!, localizer);

            query = ApplyKeysetFilter(query, keySelector, lastKey, lastId, descending);
        }

        query = descending
            ? query.OrderByDescending(keySelector).ThenByDescending(e => e.Id)
            : query.OrderBy(keySelector).ThenBy(e => e.Id);

        var param = Expression.Parameter(typeof(TEntity), "e");

        var keyExpr = ReplaceParameter(keySelector, param);
        var dtoExpr = ReplaceParameter(selector, param);
        var idExpr = Expression.Property(param, nameof(IEntity.Id));

        var anonType = typeof(KeysetRow<TDto, TKey>);

        var newExpr = Expression.MemberInit(
            Expression.New(anonType),
            Expression.Bind(anonType.GetProperty(nameof(KeysetRow<,>.Key))!, keyExpr),
            Expression.Bind(anonType.GetProperty(nameof(KeysetRow<,>.Id))!, idExpr),
            Expression.Bind(anonType.GetProperty(nameof(KeysetRow<,>.Dto))!, dtoExpr)
        );

        var selectorExpr = Expression.Lambda<Func<TEntity, KeysetRow<TDto, TKey>>>(newExpr, param);

        var rows = await query
            .Select(selectorExpr)
            .Take(pagination.Take + 1)
            .ToListAsync(cancellationToken);

        var hasMore = rows.Count > pagination.Take;

        var page = rows.Take(pagination.Take).ToList();

        string? nextCursor = null;

        if (hasMore)
        {
            var last = page.Last();
            nextCursor = CursorHelper.EncodeComposite(last.Key, last.Id);
        }

        var items = page.Select(x => x.Dto).ToList();

        return new KeysetPaginatedResult<TDto>(
            items.Count,
            nextCursor,
            items);
    }

    private static IQueryable<TEntity> ApplyPaging<TEntity>(
        IQueryable<TEntity> query,
        OffsetPaginationParam pagination,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy)
    {
        IQueryable<TEntity> ordered = orderBy(query);

        if (pagination.IsPagingEnabled)
        {
            ordered = ordered
                .Skip(pagination.Skip)
                .Take(pagination.Take);
        }

        return ordered;
    }

    private static IQueryable<TEntity> ApplyKeysetFilter<TEntity, TKey>(
        IQueryable<TEntity> query,
        Expression<Func<TEntity, TKey>> keySelector,
        TKey lastKey,
        Guid lastId,
        bool descending)
        where TEntity : IEntity
        where TKey : IComparable<TKey>
    {
        var param = keySelector.Parameters[0];
        var key = keySelector.Body;

        var keyConst = Expression.Constant(lastKey);
        var idProp = Expression.Property(param, nameof(IEntity.Id));
        var idConst = Expression.Constant(lastId);

        Expression condition;

        if (descending)
        {
            condition = Expression.OrElse(
                Expression.LessThan(key, keyConst),
                Expression.AndAlso(
                    Expression.Equal(key, keyConst),
                    Expression.LessThan(idProp, idConst)
                )
            );
        }
        else
        {
            condition = Expression.OrElse(
                Expression.GreaterThan(key, keyConst),
                Expression.AndAlso(
                    Expression.Equal(key, keyConst),
                    Expression.GreaterThan(idProp, idConst)
                )
            );
        }

        var lambda = Expression.Lambda<Func<TEntity, bool>>(condition, param);

        return query.Where(lambda);
    }

    private static Expression ReplaceParameter(LambdaExpression expression, ParameterExpression newParam)
    {
        var visitor = new ReplaceExpressionVisitor(expression.Parameters[0], newParam);
        return visitor.Visit(expression.Body)!;
    }
}
