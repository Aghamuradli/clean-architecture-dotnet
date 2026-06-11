using Microsoft.AspNetCore.Authorization;

namespace CleanArchitecture.Api.Filters;

public sealed class PermissionAuthorizeAttribute : AuthorizeAttribute
{
    public PermissionAuthorizeAttribute(string permission)
    {
        Policy = permission;
    }
}