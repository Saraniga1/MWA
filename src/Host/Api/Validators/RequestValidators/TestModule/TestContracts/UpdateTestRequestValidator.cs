using Api.Models.RequestModels.TestModule.TestContracts;

using Application.Abstractions.Localization;

namespace Api.Validators.RequestValidators.TestModule.TestContracts;

public class UpdateTestRequestValidator : AbstractValidator<UpdateTestRequest>
{
    public UpdateTestRequestValidator(ILocalizationService localizer)
    {
        RuleFor(x => x.Test)
            .NotNull()
            .WithMessage(localizer.Get(CommonValidationLocalizationKeys.Required));

        RuleFor(x => x.Test)
            .SetValidator(new UpdateTestDtoValidator(localizer)!)
            .When(x => x.Test != null);
    }
}
