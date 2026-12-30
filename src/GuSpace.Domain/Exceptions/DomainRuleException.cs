namespace GuSpace.Domain.Exceptions;

public sealed class DomainRuleException(string message) : DomainException(message);