using System.Security.Claims;
using CleanArchitecture.Domain.Users;

namespace CleanArchitecture.Application.Abstractions.Auth;

public interface ITokenService
{
    AccessToken CreateToken(
        AppUser user,
        IList<string>? roles,
        List<string>? permissions,
        List<Claim>? customClaims = null);
}