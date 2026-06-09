namespace Application.Models.AppSettings;

public class TokenExpirationSettings
{
    public int MemberVerifyTokenMinutes { get; set; }
    public int MemberRegisterTokenMinutes { get; set; }
    public int MemberAccessTokenMinutes { get; set; }
    public int MemberRefreshTokenDays { get; set; }
    public int SystemUserVerifyTokenMinutes { get; set; }
    public int SystemUserAccessTokenMinutes { get; set; }
    public int SystemUserRefreshTokenDays { get; set; }
}
