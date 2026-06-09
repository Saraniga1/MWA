using Api.Models.RequestModels.TestModule.TestContracts;

using Application.Abstractions.Localization;

namespace Api.Validators.RequestValidators.TestModule.TestContracts;

public class CreateTestRequestValidator : AbstractValidator<CreateTestRequest>
{
    public CreateTestRequestValidator(ILocalizationService localizer)
    {
        RuleFor(x => x.Test)
            .NotNull()
            .WithMessage(localizer.Get(CommonValidationLocalizationKeys.Required));

        RuleFor(x => x.Test)
            .SetValidator(new CreateTestDtoValidator(localizer)!)
            .When(x => x.Test != null);
    }
}
