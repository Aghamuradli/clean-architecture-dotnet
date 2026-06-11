namespace CleanArchitecture.Application.Abstractions.Auth;
public interface ICurrentUserService
{
    int? UserId { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}