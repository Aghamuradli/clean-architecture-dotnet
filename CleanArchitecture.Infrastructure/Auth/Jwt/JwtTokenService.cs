using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using CleanArchitecture.Application.Abstractions.Auth;
using CleanArchitecture.Application.Abstractions.Services;
using CleanArchitecture.Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CleanArchitecture.Infrastructure.Auth.Jwt;

public sealed class JwtTokenService : ITokenService
{
    private readonly TokenOptions _tokenOptions;
    private readonly IDateTimeService _dateTimeService;

    public JwtTokenService(
        IConfiguration configuration,
        IDateTimeService dateTimeService)
    {
        _dateTimeService = dateTimeService;
        _tokenOptions = configuration
            .GetSection("TokenOptions")
            .Get<TokenOptions>()!;
    }

    public AccessToken CreateToken(
        AppUser user,
        IList<string>? roles,
        List<string>? permissions,
        List<Claim>? customClaims = null)
    {
        var expiration = _dateTimeService.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);

        var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
        var signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);

        var claims = CreateClaims(user, roles, permissions, customClaims);

        var jwt = new JwtSecurityToken(
            issuer: _tokenOptions.Issuer,
            audience: _tokenOptions.Audience,
            notBefore: _dateTimeService.Now,
            expires: expiration,
            claims: claims,
            signingCredentials: signingCredentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return new AccessToken
        {
            Token = token,
            Expiration = expiration,
            RefreshToken = CreateRefreshToken(),
            RefreshTokenLifeTime = _tokenOptions.RefreshTokenLifeTime
        };
    }

    private static List<Claim> CreateClaims(
        AppUser user,
        IList<string>? roles,
        List<string>? permissions,
        List<Claim>? customClaims)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()!),
            new(ClaimTypes.Name, user.Email ?? "user"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (customClaims is not null)
            claims.AddRange(customClaims);

        if (roles is not null)
        {
            foreach (var role in roles.Where(x => !string.IsNullOrWhiteSpace(x)))
                claims.Add(new Claim(ClaimTypes.Role, role));
        }

        if (permissions is not null)
        {
            foreach (var permission in permissions.Where(x => !string.IsNullOrWhiteSpace(x)))
                claims.Add(new Claim(CustomClaimTypes.Permission, permission));
        }

        return claims;
    }

    private static string CreateRefreshToken()
    {
        var bytes = new byte[32];

        using var random = RandomNumberGenerator.Create();
        random.GetBytes(bytes);

        return Convert.ToBase64String(bytes);
    }
}