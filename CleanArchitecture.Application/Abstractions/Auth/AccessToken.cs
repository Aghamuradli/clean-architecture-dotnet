namespace CleanArchitecture.Application.Abstractions.Auth;

public sealed class AccessToken
{
    public string Token { get; set; } = default!;
    public DateTime Expiration { get; set; }
    public string RefreshToken { get; set; } = default!;
    public int RefreshTokenLifeTime { get; set; }
}