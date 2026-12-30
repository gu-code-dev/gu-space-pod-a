using GuSpace.Domain.Enums;
using GuSpace.Domain.Exceptions;

namespace GuSpace.Domain.Entities;

public sealed class Space
{
    private readonly List<SpaceMember> _members = [];
    private readonly List<Channel> _channels = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public JoinRule JoinRule { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyCollection<SpaceMember> Members => _members.AsReadOnly();
    public IReadOnlyCollection<Channel> Channels => _channels.AsReadOnly();

    private Space()
    {
    }

    private Space(
        Guid id,
        string name,
        string description,
        JoinRule joinRule,
        Guid? departmentId,
        DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        JoinRule = joinRule;
        DepartmentId = departmentId;
        CreatedAt = createdAt;
    }

    public static Space Create(
        string name,
        JoinRule joinRule,
        User creator,
        string description = "",
        Guid? departmentId = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(creator);

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Space name is required.", nameof(name));
        }

        DateTimeOffset now = utcNow ?? DateTimeOffset.UtcNow;
        Space space = new(
            Guid.NewGuid(),
            name.Trim(),
            description.Trim(),
            joinRule,
            departmentId,
            now);

        space._members.Add(new SpaceMember(space.Id, creator.Id, SpaceRole.Admin, now));
        return space;
    }

    public bool IsMember(Guid userId) => _members.Any(m => m.UserId == userId);

    public SpaceMember? GetMember(Guid userId) => _members.FirstOrDefault(m => m.UserId == userId);

    public SpaceMember Join(User user, DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (JoinRule == JoinRule.Invite)
        {
            throw new DomainRuleException($"Space '{Name}' is invite-only.");
        }

        return AddMemberInternal(user.Id, SpaceRole.Member, utcNow ?? DateTimeOffset.UtcNow);
    }

    public SpaceMember AddMember(User actor, User target, SpaceRole role = SpaceRole.Member, DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(target);

        SpaceMember? actorMembership = GetMember(actor.Id);
        bool canManage = actor.Role == Role.Admin || actorMembership?.Role == SpaceRole.Admin;
        if (!canManage)
        {
            throw new DomainRuleException("Only a space admin or system admin can add members to this space.");
        }

        return AddMemberInternal(target.Id, role, utcNow ?? DateTimeOffset.UtcNow);
    }

    public void UpdateMemberRole(User actor, Guid targetUserId, SpaceRole newRole)
    {
        ArgumentNullException.ThrowIfNull(actor);

        SpaceMember? actorMembership = GetMember(actor.Id);
        bool canManage = actor.Role == Role.Admin || actorMembership?.Role == SpaceRole.Admin;
        if (!canManage)
        {
            throw new DomainRuleException("Only a space admin or system admin can update member roles.");
        }

        SpaceMember targetMembership = GetMember(targetUserId)
            ?? throw new NotAMemberException($"User '{targetUserId}' is not a member of space '{Name}'.");

        targetMembership.SetRole(newRole);
    }

    public Channel CreateChannel(
        string name,
        ChannelType type,
        User creator,
        string description = "",
        DateTimeOffset? utcNow = null)
    {
        Channel channel = Channel.Create(this, name, type, creator, description, utcNow);
        _channels.Add(channel);
        return channel;
    }

    private SpaceMember AddMemberInternal(Guid userId, SpaceRole role, DateTimeOffset joinedAt)
    {
        if (IsMember(userId))
        {
            throw new DomainRuleException($"User '{userId}' is already a member of space '{Name}'.");
        }

        SpaceMember member = new(Id, userId, role, joinedAt);
        _members.Add(member);
        return member;
    }
}