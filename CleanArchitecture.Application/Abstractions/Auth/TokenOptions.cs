namespace CleanArchitecture.Application.Abstractions.Auth;

public sealed class TokenOptions
{
    public string Audience { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public int AccessTokenExpiration { get; set; }
    public string SecurityKey { get; set; } = default!;
    public int RefreshTokenLifeTime { get; set; }
}