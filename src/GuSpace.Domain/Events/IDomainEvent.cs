namespace GuSpace.Domain.Events;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}