namespace Application.Models.Dtos.Common;

public partial record KeysetPaginationRequestDto
{
    public KeysetPaginationParam ToParam()
        => new(PageSize, After);
}
