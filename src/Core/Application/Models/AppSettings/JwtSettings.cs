namespace Application.Models.AppSettings;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public TokenExpirationSettings TokenExpirations { get; set; } = default!;
}
