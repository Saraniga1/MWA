using Api.Common.Wrappers;

namespace Api.Common.Results;

public abstract class ResultMarkerBase : IActionResult
{
    public abstract object? GetValue();

    public abstract bool IsError { get; }

    public abstract ApiError? GetError(HttpContext context);

    public abstract int GetStatusCode();

    public ObjectResult ToWrappedObjectResult(HttpContext httpContext)
    {
        var response = IsError
            ? ApiResponse.Failure(GetError(httpContext)!, httpContext.TraceIdentifier)
            : ApiResponse.Success(GetValue(), httpContext.TraceIdentifier);

        return new ObjectResult(response)
        {
            StatusCode = GetStatusCode()
        };
    }

    public Task ExecuteResultAsync(ActionContext context)
        => ToWrappedObjectResult(context.HttpContext).ExecuteResultAsync(context);
}
