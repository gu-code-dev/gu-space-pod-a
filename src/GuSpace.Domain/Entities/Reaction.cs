namespace GuSpace.Domain.Entities;

public sealed class Reaction
{
    public Guid Id { get; private set; }
    public Guid MessageId { get; private set; }
    public Guid UserId { get; private set; }
    public string Emoji { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private Reaction()
    {
    }

    internal Reaction(Guid messageId, Guid userId, string emoji, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        MessageId = messageId;
        UserId = userId;
        Emoji = emoji;
        CreatedAt = createdAt;
    }
}