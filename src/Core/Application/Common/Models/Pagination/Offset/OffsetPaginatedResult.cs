using System.Text.Json.Serialization;

namespace Application.Common.Models.Pagination.Offset;

public record OffsetPaginatedResult<T>(
    int? PageNumber,
    int? PageSize,
    int TotalCount,
    List<T> Items)
{
    [JsonIgnore]
    public int? RequestedPageSize { get; init; }

    public int TotalPages =>
        RequestedPageSize.HasValue && RequestedPageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)RequestedPageSize.Value)
        : 1;

    public bool HasNextPage =>
        PageNumber.HasValue && PageNumber < TotalPages;

    public bool HasPreviousPage =>
        PageNumber.HasValue && PageNumber > 1;

    public int StartIndex => ((PageNumber ?? 1) - 1) * (RequestedPageSize ?? 1) + 1;

    public int EndIndex => Items.Count == 0 ? 0 : StartIndex + Items.Count - 1;

    public static OffsetPaginatedResult<T> Create(
        int? pageNumber,
        int? requestedPageSize,
        int totalCount,
        List<T> items)
        => new(pageNumber, items.Count, totalCount, items)
        {
            RequestedPageSize = requestedPageSize
        };

    public OffsetPaginatedResult<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        var mapped = Items.Select(selector).ToList();

        return new OffsetPaginatedResult<TResult>(
            PageNumber,
            mapped.Count,
            TotalCount,
            mapped)
        {
            RequestedPageSize = RequestedPageSize
        };
    }
}
