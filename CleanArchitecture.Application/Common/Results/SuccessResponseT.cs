using CleanArchitecture.Application.Common.Constants;

namespace CleanArchitecture.Application.Common.Results;

public record SuccessResponse<T>(int StatusCode, T Data, string Message)
    : SuccessResponse(StatusCode, Message)
{
    public static SuccessResponse<T> Ok(T data, string? message = null)
        => new(200, data, EnsureMessage(message, ResponseMessages.Ok));

    public static SuccessResponse<T> Created(T data, string? message = null)
        => new(201, data, EnsureMessage(message, ResponseMessages.Created));

    public static SuccessResponse<T> Accepted(T data, string? message = null)
        => new(202, data, EnsureMessage(message, ResponseMessages.Accepted));
}