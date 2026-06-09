namespace Application.Models.Dtos.Common;

public partial record KeysetPaginationRequestDto(int PageSize, string? After = null);
