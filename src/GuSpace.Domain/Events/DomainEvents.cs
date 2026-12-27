namespace GuSpace.Domain.Events;

public sealed record MessagePosted(
    Guid MessageId,
    Guid ChannelId,
    Guid AuthorId,
    DateTimeOffset OccurredAt);

public sealed record UserMentioned(
    Guid MessageId,
    Guid ChannelId,
    Guid MentionedByUserId,
    string TargetName,
    DateTimeOffset OccurredAt);