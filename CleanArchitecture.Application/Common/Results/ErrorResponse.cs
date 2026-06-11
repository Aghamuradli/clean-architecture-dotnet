using CleanArchitecture.Application.Common.Constants;

namespace CleanArchitecture.Application.Common.Results;

public record ErrorResponse(int StatusCode, string Message)
    : BaseResponse(StatusCode, Message)
{
    public static ErrorResponse NotFound(string? message = null)
        => new(404, EnsureMessage(message, ResponseMessages.NotFound));

    public static ErrorResponse ServerError(string? message = null)
        => new(500, EnsureMessage(message, ResponseMessages.ServerError));

    public static ErrorResponse BadRequest(string? message = null)
        => new(400, EnsureMessage(message, ResponseMessages.BadRequest));

    public static ErrorResponse Unauthorized(string? message = null)
        => new(401, EnsureMessage(message, ResponseMessages.Unauthorized));

    public static ErrorResponse Forbidden(string? message = null)
        => new(403, EnsureMessage(message, ResponseMessages.Forbidden));
}