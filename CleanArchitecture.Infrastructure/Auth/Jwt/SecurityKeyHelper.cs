using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CleanArchitecture.Infrastructure.Auth.Jwt;

public static class SecurityKeyHelper
{
    public static SecurityKey CreateSecurityKey(string securityKey)
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
    }
}