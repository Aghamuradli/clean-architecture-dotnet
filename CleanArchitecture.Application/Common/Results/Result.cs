namespace CleanArchitecture.Application.Common.Results;

public class Result<TSuccess, TError>
{
    private Result(bool isSuccess, TSuccess? success, TError? error)
    {
        IsSuccess = isSuccess;
        Success = success;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public TSuccess? Success { get; }
    public TError? Error { get; }

    public static Result<TSuccess, TError> Succeed(TSuccess success)
        => new(true, success, default);

    public static Result<TSuccess, TError> Failure(TError error)
        => new(false, default, error);
}