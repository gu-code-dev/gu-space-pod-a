namespace GuSpace.Domain.Events;

public sealed record MessagePosted(
    Guid MessageId,
    Guid ChannelId,
    Guid SpaceId,
    Guid AuthorId,
    DateTimeOffset OccurredAt) : IDomainEvent;