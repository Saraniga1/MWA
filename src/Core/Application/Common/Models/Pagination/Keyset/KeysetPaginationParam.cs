namespace Application.Common.Models.Pagination.Keyset;

public partial record KeysetPaginationParam(int PageSize, string? After = null)
{
    private const int MaxPageSize = 100;
    public int Take => Math.Min(PageSize, MaxPageSize);

    public bool HasAfter => !string.IsNullOrWhiteSpace(After);
}
