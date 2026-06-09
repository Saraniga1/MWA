using Application.Models.AppSettings;

namespace Api.Validators.AppSettingsValidators;

internal class ConnectionStringsSettingsValidator : AbstractValidator<ConnectionStringsSettings>
{
    public ConnectionStringsSettingsValidator()
    {
        RuleFor(x => x.Postgresql)
            .NotEmpty().WithMessage("ConnectionStrings:Postgresql is required");
    }
}
