using CleanArchitecture.Application.Abstractions.Auth;
using Microsoft.AspNetCore.Authorization;

namespace CleanArchitecture.Infrastructure.Auth.Permissions;

public sealed class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims.Any(x =>
            x.Type == CustomClaimTypes.Permission &&
            x.Value == requirement.Permission);

        if (hasPermission)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}