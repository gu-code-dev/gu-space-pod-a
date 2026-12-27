using GuSpace.Domain.Enums;
using GuSpace.Domain.Exceptions;

namespace GuSpace.Domain.Entities;

public sealed class Message
{
    private static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(15);

    private readonly List<Mention> _mentions = new();
    private readonly List<Reaction> _reactions = new();

    public Guid Id { get; private set; }
    public Guid ChannelId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Content { get; private set; }
    public MessageStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? EditedAt { get; private set; }
    public IReadOnlyCollection<Mention> Mentions => _mentions.AsReadOnly();
    public IReadOnlyCollection<Reaction> Reactions => _reactions.AsReadOnly();

    internal Message(
        Guid id,
        Guid channelId,
        Guid authorId,
        string content,
        DateTimeOffset createdAt)
    {
        Id = id;
        ChannelId = channelId;
        AuthorId = authorId;
        Content = content;
        Status = MessageStatus.Active;
        CreatedAt = createdAt;
    }

    internal void AddMention(Mention mention)
    {
        _mentions.Add(mention);
    }

    public void Edit(Guid editorUserId, string newContent, DateTimeOffset editedAt)
    {
        if (editorUserId != AuthorId)
        {
            throw new DomainRuleException("Only the message author can edit this message.");
        }

        if (Status == MessageStatus.Deleted)
        {
            throw new DomainRuleException("Deleted messages cannot be edited.");
        }

        if (string.IsNullOrWhiteSpace(newContent))
        {
            throw new ArgumentException("Message content cannot be empty.", nameof(newContent));
        }

        TimeSpan elapsed = editedAt - CreatedAt;
        if (elapsed > EditWindow)
        {
            throw new EditWindowClosedException(
                "Messages can only be edited within 15 minutes of posting.");
        }

        Content = newContent.Trim();
        Status = MessageStatus.Edited;
        EditedAt = editedAt;
    }

    public void Delete(Guid requesterUserId)
    {
        if (requesterUserId != AuthorId)
        {
            throw new DomainRuleException("Only the message author can delete this message.");
        }

        Status = MessageStatus.Deleted;
    }

    public Reaction AddReaction(Guid userId, string emoji, DateTimeOffset? createdAt = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(emoji))
        {
            throw new ArgumentException("Emoji cannot be empty.", nameof(emoji));
        }

        var reaction = new Reaction(
            Guid.NewGuid(),
            Id,
            userId,
            emoji.Trim(),
            createdAt ?? DateTimeOffset.UtcNow);

        _reactions.Add(reaction);
        return reaction;
    }
}