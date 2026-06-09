using Application.Abstractions.Localization;
using Application.Models.Dtos.TestModule.TestContracts;

namespace Api.Validators.RequestValidators.TestModule.TestContracts;

public class CreateTestDtoValidator : AbstractValidator<CreateTestDto>
{
    public CreateTestDtoValidator(ILocalizationService localizer)
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage(localizer.Get(CommonValidationLocalizationKeys.Required));
    }
}

public class UpdateTestDtoValidator : AbstractValidator<UpdateTestDto>
{
    public UpdateTestDtoValidator(ILocalizationService localizer)
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage(localizer.Get(CommonValidationLocalizationKeys.Required));
    }
}
