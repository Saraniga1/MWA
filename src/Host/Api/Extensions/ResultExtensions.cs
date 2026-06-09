using Api.Common.Results;

using Application.Common.Models.ResultModels;

namespace Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return new ResultMarker<T>(result);
    }
}
