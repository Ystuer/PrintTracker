namespace PrintTracker.Domain.Exceptions;

public abstract class DomainException(string message) : Exception(message);
public sealed class DomainValidationException(string message) : DomainException(message);
public sealed class DomainRuleException(string message) : DomainException(message);
