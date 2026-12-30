namespace GuSpace.Domain.Exceptions;

public sealed class NotAMemberException(string message) : DomainException(message);