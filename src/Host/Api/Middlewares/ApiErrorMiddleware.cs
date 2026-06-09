using Api.Common.Wrappers;

using Application.Abstractions.Localization;
using Application.Common.Constants;

namespace Api.Middlewares;

public class ApiErrorMiddleware(
    RequestDelegate _next,
    ILogger<ApiErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, ILocalizationService localizer)
    {
        try
        {
            await _next(context);

            if (context.Response.StatusCode >= 400 && !context.Response.HasStarted)
            {
                await HandleStatusCodeAsync(context, localizer);
            }
        }
        catch (OperationCanceledException)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
                context.Response.ContentType = "application/json";
                var error = ApiError.Create("Request Cancelled", "The request was cancelled by the client.", 499, "REQUEST_CANCELLED");
                var apiResponse = ApiResponse.Failure(error, context.TraceIdentifier);
                try
                {
                    await context.Response.WriteAsJsonAsync(apiResponse);
                }
                catch
                {
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unhandled exception for {Method} {Path}. RequestId: {RequestId}",
                context.Request.Method,
                context.Request.Path.Value,
                context.TraceIdentifier);

            await HandleExceptionAsync(context, ex, localizer);
        }
    }

    private static Task HandleStatusCodeAsync(HttpContext context, ILocalizationService localizer)
    {
        var requestId = context.TraceIdentifier;
        var code = context.Response.StatusCode switch
        {
            401 => ErrorCodes.Unauthorized,
            402 => ErrorCodes.PaymentRequired,
            403 => ErrorCodes.Forbidden,
            404 => ErrorCodes.NotFound,
            405 => ErrorCodes.MethodNotAllowed,
            477 => ErrorCodes.NotMutuallyMatched,
            _ => ErrorCodes.Error
        };

        var titleKey = context.Response.StatusCode switch
        {
            401 => WrapperErrorLocalizationKeys.Title.Unauthorized,
            402 => WrapperErrorLocalizationKeys.Title.PaymentRequired,
            403 => WrapperErrorLocalizationKeys.Title.Forbidden,
            404 => WrapperErrorLocalizationKeys.Title.NotFound,
            405 => WrapperErrorLocalizationKeys.Title.MethodNotAllowed,
            477 => WrapperErrorLocalizationKeys.Title.NotMutuallyMatched,
            _ => WrapperErrorLocalizationKeys.Title.ApplicationError
        };

        var detailKey = context.Response.StatusCode switch
        {
            401 => WrapperErrorLocalizationKeys.Detail.Unauthorized,
            402 => WrapperErrorLocalizationKeys.Detail.PaymentRequired,
            403 => WrapperErrorLocalizationKeys.Detail.Forbidden,
            404 => WrapperErrorLocalizationKeys.Detail.NotFound,
            405 => WrapperErrorLocalizationKeys.Detail.MethodNotAllowed,
            477 => WrapperErrorLocalizationKeys.Detail.NotMutuallyMatched,
            _ => WrapperErrorLocalizationKeys.Detail.Unexpected
        };

        var title = localizer.Get(titleKey);
        var detail = context.Response.StatusCode switch
        {
            404 => localizer.Get(detailKey, context.Request.Path),
            405 => localizer.Get(detailKey, context.Request.Method),
            _ => localizer.Get(detailKey)
        };

        var error = ApiError.Create(title, detail, context.Response.StatusCode, code);
        var apiResponse = ApiResponse.Failure(error, requestId);

        context.Response.ContentType = "application/json";
        return context.Response.WriteAsJsonAsync(apiResponse);
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex, ILocalizationService localizer)
    {
        var requestId = context.TraceIdentifier;

        var title = localizer.Get(WrapperErrorLocalizationKeys.Title.Internal);
        var detail = localizer.Get(WrapperErrorLocalizationKeys.Detail.Internal);

        var error = ApiError.Create(
            title,
            detail,
            StatusCodes.Status500InternalServerError,
            ErrorCodes.InternalError
        );

        var apiResponse = ApiResponse.Failure(error, requestId);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return context.Response.WriteAsJsonAsync(apiResponse);
    }
}
