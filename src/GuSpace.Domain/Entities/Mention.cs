using GuSpace.Domain.Enums;

namespace GuSpace.Domain.Entities;

public sealed class Mention
{
    public Guid Id { get; private set; }
    public Guid MessageId { get; private set; }
    public Guid? MentionedUserId { get; private set; }
    public MentionKind Kind { get; private set; }
    public string RawToken { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }

    private Mention()
    {
    }

    internal Mention(Guid messageId, MentionKind kind, string rawToken, Guid? mentionedUserId)
    {
        Id = Guid.NewGuid();
        MessageId = messageId;
        Kind = kind;
        RawToken = rawToken;
        MentionedUserId = mentionedUserId;
        IsRead = false;
    }

    public void MarkAsRead() => IsRead = true;
}