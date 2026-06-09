using Api.Common.Wrappers;
using Api.Helpers;

using Application.Abstractions.Localization;
using Application.Common.Models.ResultModels;

namespace Api.Common.Results;

public sealed class ResultMarker<T>(Result<T> result) : ResultMarkerBase
{
    private readonly Result<T> _result = result;

    private int StatusCode =>
        _result.IsSuccess
            ? StatusCodes.Status200OK
            : ErrorMapping.ToStatusCode(_result.Error.Code);

    public override bool IsError => _result.IsFailure;

    public override object? GetValue()
        => _result.IsSuccess ? _result.Value : null;

    public override ApiError? GetError(HttpContext context)
    {
        if (_result.IsSuccess)
            return null;

        var localizer = context.RequestServices.GetRequiredService<ILocalizationService>();

        return ApiError.Create(
            title: localizer.Get(WrapperErrorLocalizationKeys.Title.ApplicationError),
            detail: _result.Error.Message,
            status: StatusCode,
            code: _result.Error.Code
        );
    }

    public override int GetStatusCode() => StatusCode;
}
