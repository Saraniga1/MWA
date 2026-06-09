using Application.Models.Dtos.Common;

namespace Api.Models.RequestModels.Common;

public record OffsetPaginationRequest(OffsetPaginationRequestDto? Pagination = null);
