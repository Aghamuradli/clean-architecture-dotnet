namespace CleanArchitecture.Domain.Common.Events;

/// <summary>Base class for domain events.</summary>
public abstract class DomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; protected init; } = DateTime.UtcNow;
}
