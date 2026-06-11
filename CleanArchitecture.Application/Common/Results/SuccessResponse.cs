using CleanArchitecture.Application.Common.Constants;

namespace CleanArchitecture.Application.Common.Results;

public record SuccessResponse(int StatusCode, string Message)
    : BaseResponse(StatusCode, Message)
{
    public static SuccessResponse Ok(string? message = null)
        => new(200, EnsureMessage(message, ResponseMessages.Ok));

    public static SuccessResponse Created(string? message = null)
        => new(201, EnsureMessage(message, ResponseMessages.Created));

    public static SuccessResponse Accepted(string? message = null)
        => new(202, EnsureMessage(message, ResponseMessages.Accepted));

    public static SuccessResponse NoContent(string? message = null)
        => new(204, EnsureMessage(message, ResponseMessages.NoContent));
}