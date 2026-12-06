using PrintTracker.Domain.Exceptions;
using System.Runtime.CompilerServices;

namespace PrintTracker.Domain.Common;

public static class Guard
{
    public static void NotEmpty(string? value, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException($"{name} is required.");
    }

    public static void Positive(int value, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value <= 0)
            throw new DomainValidationException($"{name} must be greater than 0.");
    }

    public static void Positive(double value, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value <= 0)
            throw new DomainValidationException($"{name} must be greater than 0.");
    }

    public static void Positive(decimal value, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value <= 0)
            throw new DomainValidationException($"{name} must be greater than 0.");
    }
}
