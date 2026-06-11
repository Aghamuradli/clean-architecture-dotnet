namespace CleanArchitecture.Domain.Common.Events;

/// <summary>Marker interface for domain events raised by entities.</summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
