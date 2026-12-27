using GuSpace.Domain.Enums;
using GuSpace.Domain.Events;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.Services;

namespace GuSpace.Domain.Entities;

public sealed class Channel
{
    private const int LargeChannelThreshold = 50;

    private readonly List<Membership> _memberships = new();
    private readonly List<Message> _messages = new();
    private readonly List<object> _domainEvents = new();

    public Guid Id { get; private set; }
    public Guid SpaceId { get; private set; }
    public string Name { get; private set; }
    public ChannelType Type { get; private set; }
    public IReadOnlyCollection<Membership> Memberships => _memberships.AsReadOnly();
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    internal Channel(Guid id, Guid spaceId, string name, ChannelType type)
    {
        Id = id;
        SpaceId = spaceId;
        Name = name;
        Type = type;
    }

    public Membership Join(Space space, User user, DateTimeOffset? joinedAt = null)
    {
        ArgumentNullException.ThrowIfNull(space);
        ArgumentNullException.ThrowIfNull(user);

        if (space.Id != SpaceId)
        {
            throw new NotAMemberException("Channel belongs to a different space.");
        }

        if (!space.IsMember(user.Id))
        {
            throw new NotAMemberException("Only members of the parent space can join this channel.");
        }

        if (IsMember(user.Id))
        {
            throw new DomainRuleException("User is already a member of this channel.");
        }

        var membership = new Membership(
            Guid.NewGuid(),
            Id,
            user.Id,
            joinedAt ?? DateTimeOffset.UtcNow);

        _memberships.Add(membership);
        return membership;
    }

    public bool IsMember(Guid userId)
    {
        foreach (Membership membership in _memberships)
        {
            if (membership.UserId == userId)
            {
                return true;
            }
        }

        return false;
    }

    public Message PostMessage(
        Space space,
        User author,
        string content,
        DateTimeOffset? postedAt = null)
    {
        ArgumentNullException.ThrowIfNull(space);
        ArgumentNullException.ThrowIfNull(author);

        if (space.Id != SpaceId)
        {
            throw new NotAMemberException("Channel does not belong to the provided space.");
        }

        SpaceMember? spaceMember = space.GetMember(author.Id);
        if (spaceMember is null || !IsMember(author.Id))
        {
            throw new NotAMemberException("Only channel members can post messages.");
        }

        if (spaceMember.SpaceRole == SpaceRole.ReadOnly)
        {
            throw new DomainRuleException("Read-only members are not allowed to post messages.");
        }

        bool isPrivileged = author.IsFacultyOrAdmin() || spaceMember.SpaceRole == SpaceRole.Admin;

        if (Type == ChannelType.Announcement && !isPrivileged)
        {
            throw new DomainRuleException("Only faculty and admins can post in announcement channels.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Message content cannot be empty.", nameof(content));
        }

        IReadOnlyList<ParsedMention> parsedMentions = MentionParser.Parse(content);
        bool hasChannelMention = false;
        foreach (ParsedMention mention in parsedMentions)
        {
            if (mention.IsChannelMention)
            {
                hasChannelMention = true;
                break;
            }
        }

        if (hasChannelMention && _memberships.Count > LargeChannelThreshold && !isPrivileged)
        {
            throw new DomainRuleException(
                "Only faculty and admins can use @channel in channels with more than 50 members.");
        }

        DateTimeOffset timestamp = postedAt ?? DateTimeOffset.UtcNow;
        var message = new Message(
            Guid.NewGuid(),
            Id,
            author.Id,
            content.Trim(),
            timestamp);

        foreach (ParsedMention parsed in parsedMentions)
        {
            var mentionEntity = new Mention(
                Guid.NewGuid(),
                message.Id,
                parsed.Target,
                parsed.IsChannelMention,
                parsed.IsHereMention);

            message.AddMention(mentionEntity);

            _domainEvents.Add(new UserMentioned(
                message.Id,
                Id,
                author.Id,
                parsed.Target,
                timestamp));
        }

        _messages.Add(message);
        _domainEvents.Add(new MessagePosted(message.Id, Id, author.Id, timestamp));

        return message;
    }

    public void EditMessage(
        Guid messageId,
        Guid editorUserId,
        string newContent,
        DateTimeOffset editedAt)
    {
        Message? target = null;
        foreach (Message message in _messages)
        {
            if (message.Id == messageId)
            {
                target = message;
                break;
            }
        }

        if (target is null)
        {
            throw new DomainRuleException("Message was not found in this channel.");
        }

        target.Edit(editorUserId, newContent, editedAt);
    }
}