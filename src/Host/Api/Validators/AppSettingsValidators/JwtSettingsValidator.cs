using Application.Models.AppSettings;

namespace Api.Validators.AppSettingsValidators;

internal class JwtSettingsValidator : AbstractValidator<JwtSettings>
{
    public JwtSettingsValidator()
    {
        RuleFor(x => x.SecretKey)
            .NotEmpty().WithMessage("Jwt:SecretKey is required");

        RuleFor(x => x.Issuer)
            .NotEmpty().WithMessage("Jwt:Issuer is required");

        RuleFor(x => x.Audience)
            .NotEmpty().WithMessage("Jwt:Audience is required");

        RuleFor(x => x.TokenExpirations)
            .NotNull().WithMessage("Jwt:TokenExpirations is required")
            .SetValidator(new TokenExpirationsValidator());
    }
}

internal class TokenExpirationsValidator : AbstractValidator<TokenExpirationSettings>
{
    public TokenExpirationsValidator()
    {
        RuleFor(x => x.MemberVerifyTokenMinutes)
            .GreaterThan(0)
            .WithMessage("Jwt:TokenExpirations:MemberVerifyTokenMinutes must be greater than 0");

        RuleFor(x => x.MemberRegisterTokenMinutes)
            .GreaterThan(0)
            .WithMessage("Jwt:TokenExpirations:MemberRegisterTokenMinutes must be greater than 0");

        RuleFor(x => x.MemberAccessTokenMinutes)
            .GreaterThan(0)
            .WithMessage("Jwt:TokenExpirations:MemberAccessTokenMinutes must be greater than 0");

        RuleFor(x => x.MemberRefreshTokenDays)
            .GreaterThan(0)
            .WithMessage("Jwt:TokenExpirations:MemberRefreshTokenDays must be greater than 0");
    }
}
