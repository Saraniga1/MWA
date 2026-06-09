using Application.Models.AppSettings;

namespace Api.Validators.AppSettingsValidators;

internal class OpenApiSettingsValidator : AbstractValidator<OpenApiSettings>
{
    public OpenApiSettingsValidator()
    {
        RuleFor(x => x.Servers)
            .NotEmpty();

        RuleForEach(x => x.Servers)
            .NotEmpty()
            .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            .WithMessage("Each server must be a valid absolute URL.");
    }
}
