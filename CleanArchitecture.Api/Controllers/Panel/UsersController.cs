using CleanArchitecture.Api.Controllers.Base;
using CleanArchitecture.Api.Filters;
using CleanArchitecture.Application.Abstractions.Auth;
using CleanArchitecture.Application.Features.Users.Commands.RegisterUser;
using CleanArchitecture.Application.Features.Users.Queries.GetUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Api.Controllers.Panel;

[Route("api/panel/users")]
[ApiExplorerSettings(GroupName = "panel")]
[Authorize]
public class UsersController : BaseApiController
{
    [HttpGet]
    [PermissionAuthorize(Permissions.Users.Get)]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetUsersQuery(), cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    [PermissionAuthorize(Permissions.Users.Create)]
    public async Task<IActionResult> RegisterUser(
        [FromBody] RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return ToActionResult(result);
    }
}