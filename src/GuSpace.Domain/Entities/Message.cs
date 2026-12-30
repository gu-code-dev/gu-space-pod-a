using GuSpace.Domain.Enums;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.Parsers;

namespace GuSpace.Domain.Entities;

public sealed class Message
{
    public static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(15);

    private readonly List<Mention> _mentions = [];
    private readonly List<Reaction> _reactions = [];

    public Guid Id { get; private set; }
    public Guid ChannelId { get; private set; }
    public Guid AuthorId { get; private set; }
    public Guid? ParentMessageId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public MessageStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? EditedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public IReadOnlyCollection<Mention> Mentions => _mentions.AsReadOnly();
    public IReadOnlyCollection<Reaction> Reactions => _reactions.AsReadOnly();

    private Message()
    {
    }

    internal Message(
        Guid channelId,
        Guid authorId,
        string content,
        DateTimeOffset createdAt,
        Guid? parentMessageId = null,
        IReadOnlyDictionary<string, Guid>? memberUsernames = null)
    {
        Id = Guid.NewGuid();
        ChannelId = channelId;
        AuthorId = authorId;
        ParentMessageId = parentMessageId;
        Content = content;
        Status = MessageStatus.Active;
        CreatedAt = createdAt;

        PopulateMentionsFromText(content, memberUsernames);
    }

    public void Edit(
        Guid editorId,
        string newContent,
        DateTimeOffset utcNow,
        IReadOnlyDictionary<string, Guid>? memberUsernames = null)
    {
        if (editorId != AuthorId)
        {
            throw new DomainRuleException("Only the original author can edit this message.");
        }

        if (Status is MessageStatus.Hidden or MessageStatus.Deleted)
        {
            throw new DomainRuleException("Hidden or deleted messages cannot be edited.");
        }

        if (string.IsNullOrWhiteSpace(newContent))
        {
            throw new ArgumentException("Message content cannot be empty.", nameof(newContent));
        }

        TimeSpan elapsed = utcNow - CreatedAt;
        if (elapsed < TimeSpan.Zero || elapsed > EditWindow)
        {
            throw new EditWindowClosedException("Messages can only be edited within 15 minutes of posting.");
        }

        Content = newContent.Trim();
        EditedAt = utcNow;
        Status = MessageStatus.Edited;

        _mentions.Clear();
        PopulateMentionsFromText(Content, memberUsernames);
    }

    public Reaction AddReaction(Guid userId, string emoji, DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(emoji))
        {
            throw new ArgumentException("Emoji is required.", nameof(emoji));
        }

        string normalized = emoji.Trim();
        Reaction? existing = _reactions.FirstOrDefault(r => r.UserId == userId && r.Emoji == normalized);
        if (existing is not null)
        {
            return existing;
        }

        Reaction reaction = new(Id, userId, normalized, utcNow ?? DateTimeOffset.UtcNow);
        _reactions.Add(reaction);
        return reaction;
    }

    public bool RemoveReaction(Guid userId, string emoji)
    {
        Reaction? existing = _reactions.FirstOrDefault(r => r.UserId == userId && r.Emoji == emoji.Trim());
        return existing is not null && _reactions.Remove(existing);
    }

    public void Hide() => Status = MessageStatus.Hidden;

    public void Delete() => Status = MessageStatus.Deleted;

    private void PopulateMentionsFromText(string text, IReadOnlyDictionary<string, Guid>? memberUsernames)
    {
        IReadOnlyList<ParsedMention> parsedMentions = MentionParser.Parse(text);
        foreach (ParsedMention parsed in parsedMentions)
        {
            Guid? mentionedUserId = null;
            if (parsed.Kind == MentionKind.User &&
                memberUsernames is not null &&
                memberUsernames.TryGetValue(parsed.Token, out Guid resolvedId))
            {
                mentionedUserId = resolvedId;
            }

            _mentions.Add(new Mention(Id, parsed.Kind, parsed.RawText, mentionedUserId));
        }
    }
}