namespace CleanArchitecture.Application.Abstractions.Services;

public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}