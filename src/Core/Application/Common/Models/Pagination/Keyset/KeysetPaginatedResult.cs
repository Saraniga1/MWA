namespace Application.Common.Models.Pagination.Keyset;

public record KeysetPaginatedResult<T>(
    int PageSize,
    string? NextCursor,
    List<T> Items)
{
    public bool HasNextPage => !string.IsNullOrEmpty(NextCursor);

    public KeysetPaginatedResult<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        var mapped = Items.Select(selector).ToList();

        return new KeysetPaginatedResult<TResult>(
            mapped.Count,
            NextCursor,
            mapped);
    }
}
