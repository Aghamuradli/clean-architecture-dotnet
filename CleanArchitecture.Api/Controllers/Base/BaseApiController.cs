using CleanArchitecture.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Api.Controllers.Base;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    private IMediator? _mediator;

    protected IMediator Mediator =>
        _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

    protected IActionResult ToActionResult<TSuccess, TError>(
        Result<TSuccess, TError> result)
        where TSuccess : BaseResponse
        where TError : BaseResponse
    {
        if (result.IsSuccess && result.Success is not null)
            return StatusCode(result.Success.StatusCode, result.Success);

        if (result.IsFailure && result.Error is not null)
            return StatusCode(result.Error.StatusCode, result.Error);

        return StatusCode(500, ErrorResponse.ServerError());
    }
}