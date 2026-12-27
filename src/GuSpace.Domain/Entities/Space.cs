using GuSpace.Domain.Enums;
using GuSpace.Domain.Exceptions;

namespace GuSpace.Domain.Entities;

public sealed class Space
{
    private readonly List<SpaceMember> _members = new();
    private readonly List<Channel> _channels = new();

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public JoinRule JoinRule { get; private set; }
    public IReadOnlyCollection<SpaceMember> Members => _members.AsReadOnly();
    public IReadOnlyCollection<Channel> Channels => _channels.AsReadOnly();

    public Space(Guid id, string name, JoinRule joinRule)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Space id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Space name cannot be empty.", nameof(name));
        }

        Id = id;
        Name = name.Trim();
        JoinRule = joinRule;
    }

    public SpaceMember AddMember(User user, SpaceRole spaceRole, DateTimeOffset? joinedAt = null)
    {
        ArgumentNullException.ThrowIfNull(user);

        SpaceMember? existing = GetMember(user.Id);
        if (existing is not null)
        {
            throw new DomainRuleException("User is already a member of this space.");
        }

        var member = new SpaceMember(
            Guid.NewGuid(),
            Id,
            user.Id,
            spaceRole,
            joinedAt ?? DateTimeOffset.UtcNow);

        _members.Add(member);
        return member;
    }

    public bool IsMember(Guid userId)
    {
        return GetMember(userId) is not null;
    }

    public SpaceMember? GetMember(Guid userId)
    {
        foreach (SpaceMember member in _members)
        {
            if (member.UserId == userId)
            {
                return member;
            }
        }

        return null;
    }

    public Channel CreateChannel(string name, ChannelType type)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Channel name cannot be empty.", nameof(name));
        }

        var channel = new Channel(Guid.NewGuid(), Id, name.Trim(), type);
        _channels.Add(channel);
        return channel;
    }
}