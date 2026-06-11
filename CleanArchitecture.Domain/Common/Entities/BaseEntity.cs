namespace CleanArchitecture.Domain.Common.Entities;
public abstract class BaseEntity<T> : IEntity
{
    public required T Id { get; set; }
}
