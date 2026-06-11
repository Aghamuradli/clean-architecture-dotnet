using Microsoft.AspNetCore.Authorization;

namespace CleanArchitecture.Api.Filters;

public sealed class AuthorizeRolesAttribute : AuthorizeAttribute
{
    public AuthorizeRolesAttribute(params string[] roles)
    {
        Roles = string.Join(",", roles);
    }
}