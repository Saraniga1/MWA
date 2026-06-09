using Application.Models.AppSettings;

namespace Api.Validators.AppSettingsValidators;

internal class CorsSettingsValidator : AbstractValidator<CorsSettings>
{
    public CorsSettingsValidator()
    {
        RuleFor(x => x.AllowedOrigins)
            .NotNull()
            .WithMessage("Cors:AllowedOrigins is required");

        RuleForEach(x => x.AllowedOrigins)
            .NotEmpty()
            .WithMessage("Cors:AllowedOrigins contains an empty origin")
            .Must(BeValidOrigin)
            .WithMessage("Cors:AllowedOrigins contains an invalid origin URL");
    }

    private static bool BeValidOrigin(string origin)
    {
        return Uri.TryCreate(origin, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
