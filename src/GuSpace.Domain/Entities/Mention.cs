namespace GuSpace.Domain.Entities;

public sealed class Mention
{
    public Guid Id { get; private set; }
    public Guid MessageId { get; private set; }
    public string Target { get; private set; }
    public bool IsChannelWide { get; private set; }
    public bool IsHere { get; private set; }

    internal Mention(Guid id, Guid messageId, string target, bool isChannelWide, bool isHere)
    {
        Id = id;
        MessageId = messageId;
        Target = target;
        IsChannelWide = isChannelWide;
        IsHere = isHere;
    }
}