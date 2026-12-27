namespace GuSpace.Domain.Exceptions;

public class DomainRuleException : InvalidOperationException
{
    public DomainRuleException(string message)
        : base(message)
    {
    }
}

public sealed class NotAMemberException : DomainRuleException
{
    public NotAMemberException(string message)
        : base(message)
    {
    }
}

public sealed class EditWindowClosedException : DomainRuleException
{
    public EditWindowClosedException(string message)
        : base(message)
    {
    }
}