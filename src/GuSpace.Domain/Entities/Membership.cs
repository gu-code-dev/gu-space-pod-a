namespace GuSpace.Domain.Entities;

public sealed class Membership
{
    public Guid Id { get; private set; }
    public Guid ChannelId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    internal Membership(Guid id, Guid channelId, Guid userId, DateTimeOffset joinedAt)
    {
        Id = id;
        ChannelId = channelId;
        UserId = userId;
        JoinedAt = joinedAt;
    }
}