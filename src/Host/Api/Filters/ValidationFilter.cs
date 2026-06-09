using Api.Common.Wrappers;

using Application.Abstractions.Localization;
using Application.Common.Constants;

using FluentValidation.Results;

using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class ValidationFilter(ILocalizationService localizationService) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var serviceProvider = context.HttpContext.RequestServices;

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument == null) continue;

            var argumentType = argument.GetType();

            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
            var validators = serviceProvider.GetServices(validatorType)
                                            .Cast<IValidator>()
                                            .ToList();

            if (validators.Count == 0) continue;

            var validationFailures = new List<ValidationFailure>();

            foreach (var validator in validators)
            {
                var contextInstance = new ValidationContext<object>(argument);
                var result = await validator.ValidateAsync(contextInstance);

                if (!result.IsValid)
                {
                    validationFailures.AddRange(result.Errors);
                }
            }

            if (validationFailures.Count != 0)
            {
                var errors = validationFailures
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var error = ApiError.Create(
                    title: localizationService[WrapperErrorLocalizationKeys.Title.ValidationFailed],
                    detail: localizationService[WrapperErrorLocalizationKeys.Detail.OneOrMoreErrors],
                    status: StatusCodes.Status422UnprocessableEntity,
                    code: ErrorCodes.ValidationError)
                    .WithValidationErrors(errors);

                context.Result = new ObjectResult(
                    ApiResponse.Failure(error, context.HttpContext.TraceIdentifier))
                {
                    StatusCode = StatusCodes.Status422UnprocessableEntity
                };

                return;
            }
        }

        await next();
    }
}
