using Microsoft.AspNetCore.Authorization;

namespace CleanArchitecture.Infrastructure.Auth.Permissions;

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}