namespace GuSpace.Domain.Exceptions;

public sealed class EditWindowClosedException(string message) : DomainException(message);