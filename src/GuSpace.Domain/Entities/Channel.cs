using GuSpace.Domain.Enums;
using GuSpace.Domain.Events;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.Parsers;

namespace GuSpace.Domain.Entities;

public sealed class Channel
{
    public const int LargeChannelMentionThreshold = 50;

    private readonly List<Membership> _memberships = [];
    private readonly List<Message> _messages = [];
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; private set; }
    public Guid SpaceId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ChannelType Type { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyCollection<Membership> Memberships => _memberships.AsReadOnly();
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Channel()
    {
    }

    private Channel(
        Guid id,
        Guid spaceId,
        string name,
        string description,
        ChannelType type,
        DateTimeOffset createdAt)
    {
        Id = id;
        SpaceId = spaceId;
        Name = name;
        Description = description;
        Type = type;
        CreatedAt = createdAt;
    }

    public static Channel Create(
        Space space,
        string name,
        ChannelType type,
        User creator,
        string description = "",
        DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(space);
        ArgumentNullException.ThrowIfNull(creator);

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Channel name is required.", nameof(name));
        }

        SpaceMember creatorSpaceMember = space.GetMember(creator.Id)
            ?? throw new NotAMemberException($"User '{creator.Username}' must be a member of space '{space.Name}' to create a channel.");

        if (type == ChannelType.Announcement &&
            !creator.IsFacultyOrAdmin() &&
            creatorSpaceMember.Role != SpaceRole.Admin)
        {
            throw new DomainRuleException("Only faculty or admins can create announcement channels.");
        }

        DateTimeOffset now = utcNow ?? DateTimeOffset.UtcNow;
        Channel channel = new(
            Guid.NewGuid(),
            space.Id,
            name.Trim(),
            description.Trim(),
            type,
            now);

        channel._memberships.Add(new Membership(channel.Id, creator.Id, now));
        return channel;
    }

    public bool IsMember(Guid userId) => _memberships.Any(m => m.UserId == userId);

    public Membership AddMember(User user, Space space, DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(space);

        if (space.Id != SpaceId || !space.IsMember(user.Id))
        {
            throw new NotAMemberException(
                $"User '{user.Username}' cannot join channel '{Name}' because they are not a member of its space.");
        }

        if (IsMember(user.Id))
        {
            throw new DomainRuleException($"User '{user.Username}' is already a member of channel '{Name}'.");
        }

        Membership membership = new(Id, user.Id, utcNow ?? DateTimeOffset.UtcNow);
        _memberships.Add(membership);
        return membership;
    }

    public void RemoveMember(Guid userId)
    {
        Membership? membership = _memberships.FirstOrDefault(m => m.UserId == userId);
        if (membership is not null)
        {
            _memberships.Remove(membership);
        }
    }

    public Message PostMessage(
        User author,
        Space space,
        string content,
        DateTimeOffset utcNow,
        IReadOnlyDictionary<string, Guid>? memberUsernames = null,
        Guid? parentMessageId = null)
    {
        ArgumentNullException.ThrowIfNull(author);
        ArgumentNullException.ThrowIfNull(space);

        if (space.Id != SpaceId)
        {
            throw new NotAMemberException("Channel does not belong to the provided space.");
        }

        SpaceMember spaceMember = space.GetMember(author.Id)
            ?? throw new NotAMemberException($"User '{author.Username}' is not a member of space '{space.Name}'.");

        if (!IsMember(author.Id))
        {
            throw new NotAMemberException($"User '{author.Username}' is not a member of channel '{Name}'.");
        }

        if (spaceMember.Role == SpaceRole.ReadOnly)
        {
            throw new DomainRuleException("Read-only members cannot post messages.");
        }

        if (Type == ChannelType.Announcement && !author.IsFacultyOrAdmin())
        {
            throw new DomainRuleException("Only faculty and admins can post in announcement channels.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Message content cannot be empty.", nameof(content));
        }

        string trimmedContent = content.Trim();
        IReadOnlyList<ParsedMention> parsedMentions = MentionParser.Parse(trimmedContent);
        if (parsedMentions.Any(m => m.Kind == MentionKind.Channel) &&
            _memberships.Count > LargeChannelMentionThreshold &&
            !author.IsFacultyOrAdmin())
        {
            throw new DomainRuleException(
                $"Only faculty and admins can use @channel in channels with more than {LargeChannelMentionThreshold} members.");
        }

        Message message = new(Id, author.Id, trimmedContent, utcNow, parentMessageId, memberUsernames);
        _messages.Add(message);

        _domainEvents.Add(new MessagePosted(message.Id, Id, SpaceId, author.Id, utcNow));

        foreach (Mention mention in message.Mentions)
        {
            if (mention.Kind == MentionKind.User &&
                mention.MentionedUserId is Guid mentionedUserId &&
                mentionedUserId != author.Id)
            {
                _domainEvents.Add(new UserMentioned(message.Id, Id, mentionedUserId, author.Id, utcNow));
            }
        }

        return message;
    }

    public void EditMessage(
        Guid messageId,
        User editor,
        Space space,
        string newContent,
        DateTimeOffset utcNow,
        IReadOnlyDictionary<string, Guid>? memberUsernames = null)
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(space);

        if (space.Id != SpaceId || !space.IsMember(editor.Id) || !IsMember(editor.Id))
        {
            throw new NotAMemberException($"User '{editor.Username}' is not a member of channel '{Name}'.");
        }

        Message message = _messages.FirstOrDefault(m => m.Id == messageId)
            ?? throw new DomainRuleException($"Message '{messageId}' was not found in channel '{Name}'.");

        IReadOnlyList<ParsedMention> parsedMentions = MentionParser.Parse(newContent);
        if (parsedMentions.Any(m => m.Kind == MentionKind.Channel) &&
            _memberships.Count > LargeChannelMentionThreshold &&
            !editor.IsFacultyOrAdmin())
        {
            throw new DomainRuleException(
                $"Only faculty and admins can use @channel in channels with more than {LargeChannelMentionThreshold} members.");
        }

        message.Edit(editor.Id, newContent, utcNow, memberUsernames);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}