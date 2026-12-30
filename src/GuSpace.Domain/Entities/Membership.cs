namespace GuSpace.Domain.Entities;

public sealed class Membership
{
    public Guid Id { get; private set; }
    public Guid ChannelId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }
    public DateTimeOffset? LastReadAt { get; private set; }

    private Membership()
    {
    }

    internal Membership(Guid channelId, Guid userId, DateTimeOffset joinedAt)
    {
        Id = Guid.NewGuid();
        ChannelId = channelId;
        UserId = userId;
        JoinedAt = joinedAt;
    }

    public void MarkRead(DateTimeOffset readAt) => LastReadAt = readAt;
}