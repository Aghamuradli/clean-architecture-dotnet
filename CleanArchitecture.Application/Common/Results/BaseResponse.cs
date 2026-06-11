namespace CleanArchitecture.Application.Common.Results;

public abstract record BaseResponse(int StatusCode, string Message)
{
    protected static string EnsureMessage(string? message, string defaultMessage)
        => string.IsNullOrWhiteSpace(message) ? defaultMessage : message;
}