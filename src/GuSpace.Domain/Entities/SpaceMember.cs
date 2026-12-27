using GuSpace.Domain.Enums;

namespace GuSpace.Domain.Entities;

public sealed class SpaceMember
{
    public Guid Id { get; private set; }
    public Guid SpaceId { get; private set; }
    public Guid UserId { get; private set; }
    public SpaceRole SpaceRole { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    internal SpaceMember(
        Guid id,
        Guid spaceId,
        Guid userId,
        SpaceRole spaceRole,
        DateTimeOffset joinedAt)
    {
        Id = id;
        SpaceId = spaceId;
        UserId = userId;
        SpaceRole = spaceRole;
        JoinedAt = joinedAt;
    }

    internal void ChangeRole(SpaceRole newRole)
    {
        SpaceRole = newRole;
    }
}