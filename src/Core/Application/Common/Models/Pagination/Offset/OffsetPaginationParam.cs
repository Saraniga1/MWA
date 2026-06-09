namespace Application.Common.Models.Pagination.Offset;

public partial record OffsetPaginationParam(int? PageNumber = null, int? PageSize = null)
{
    private const int MaxPageSize = 100;

    public bool IsPagingEnabled =>
        PageNumber.HasValue && PageSize.HasValue &&
        PageNumber > 0 && PageSize > 0;

    public int Skip => ((PageNumber ?? 1) - 1) * (PageSize ?? MaxPageSize);

    public int Take => Math.Min(PageSize ?? MaxPageSize, MaxPageSize);
}
