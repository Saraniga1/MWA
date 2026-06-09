namespace Application.Models.Dtos.Common;

public partial record OffsetPaginationRequestDto
{
    public OffsetPaginationParam ToParam()
        => new(PageNumber ?? null, PageSize ?? null);
}
