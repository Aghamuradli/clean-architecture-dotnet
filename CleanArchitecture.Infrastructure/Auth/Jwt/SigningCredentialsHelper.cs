using Microsoft.IdentityModel.Tokens;

namespace CleanArchitecture.Infrastructure.Auth.Jwt;

public static class SigningCredentialsHelper
{
    public static SigningCredentials CreateSigningCredentials(SecurityKey securityKey)
    {
        return new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
    }
}