namespace GuSpace.Domain.Entities;

public sealed class Reaction
{
    public Guid Id { get; private set; }
    public Guid MessageId { get; private set; }
    public Guid UserId { get; private set; }
    public string Emoji { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    internal Reaction(Guid id, Guid messageId, Guid userId, string emoji, DateTimeOffset createdAt)
    {
        Id = id;
        MessageId = messageId;
        UserId = userId;
        Emoji = emoji;
        CreatedAt = createdAt;
    }
}