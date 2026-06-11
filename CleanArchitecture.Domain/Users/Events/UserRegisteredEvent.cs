using CleanArchitecture.Domain.Common.Events;

namespace CleanArchitecture.Domain.Users.Events;

/// <summary>Raised when a new user is registered.</summary>
public sealed class UserRegisteredEvent : DomainEvent
{
    public Guid UserId { get; }

    public UserRegisteredEvent(Guid userId) => UserId = userId;
}
