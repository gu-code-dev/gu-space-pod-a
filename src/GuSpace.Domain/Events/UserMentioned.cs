namespace GuSpace.Domain.Events;

public sealed record UserMentioned(
    Guid MessageId,
    Guid ChannelId,
    Guid MentionedUserId,
    Guid MentionedByUserId,
    DateTimeOffset OccurredAt) : IDomainEvent;