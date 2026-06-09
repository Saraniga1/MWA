using Application.Common.Constants;

namespace Api.Helpers;

public static class ErrorMapping
{
    public static int ToStatusCode(string code) =>
        code switch
        {
            ErrorCodes.BadRequest => StatusCodes.Status400BadRequest,
            ErrorCodes.NotFound => StatusCodes.Status404NotFound,
            ErrorCodes.ValidationError => StatusCodes.Status422UnprocessableEntity,
            ErrorCodes.Conflict => StatusCodes.Status409Conflict,
            ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCodes.TokenTypeNotAllowed => StatusCodes.Status401Unauthorized,
            ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCodes.PaymentRequired => StatusCodes.Status402PaymentRequired,
            ErrorCodes.NotMutuallyMatched => 477,
            _ => StatusCodes.Status500InternalServerError
        };
}
