using GuSpace.Domain.Enums;

namespace GuSpace.Domain.Entities;

public sealed class SpaceMember
{
    public Guid Id { get; private set; }
    public Guid SpaceId { get; private set; }
    public Guid UserId { get; private set; }
    public SpaceRole Role { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    private SpaceMember()
    {
    }

    internal SpaceMember(Guid spaceId, Guid userId, SpaceRole role, DateTimeOffset joinedAt)
    {
        Id = Guid.NewGuid();
        SpaceId = spaceId;
        UserId = userId;
        Role = role;
        JoinedAt = joinedAt;
    }

    internal void SetRole(SpaceRole role) => Role = role;
}