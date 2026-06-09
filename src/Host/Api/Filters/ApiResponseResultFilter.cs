using Api.Common.Results;
using Api.Common.Wrappers;

using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class ApiResponseResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(
        ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        if (context.Result is FileResult
            or ChallengeResult
            or ForbidResult)
        {
            await next();
            return;
        }

        if (context.Result is ObjectResult { Value: IApiResponse })
        {
            await next();
            return;
        }

        switch (context.Result)
        {
            case ObjectResult { Value: ResultMarkerBase marker } obj:
                context.Result = WrapMarker(marker, context.HttpContext);
                break;

            case ResultMarkerBase marker:
                context.Result = WrapMarker(marker, context.HttpContext);
                break;

            case ObjectResult obj:
                context.Result = WrapValue(
                    obj.Value,
                    context.HttpContext,
                    obj.StatusCode);
                break;

            case EmptyResult:
                context.Result = WrapValue<object?>(
                    null,
                    context.HttpContext,
                    StatusCodes.Status200OK);
                break;
        }

        await next();
    }

    private static ObjectResult WrapMarker(
        ResultMarkerBase marker,
        HttpContext context)
        => marker.ToWrappedObjectResult(context);

    private static ObjectResult WrapValue<T>(
        T? value,
        HttpContext context,
        int? statusCode)
    {
        var response = ApiResponse.Success(value, context.TraceIdentifier);

        return new ObjectResult(response)
        {
            StatusCode = statusCode ?? StatusCodes.Status200OK
        };
    }
}
