namespace EyeCamp.Application.Exceptions;

/// <summary>Represents a database uniqueness constraint violation.</summary>
public sealed class UniqueConstraintViolationException(
    string constraintName,
    Exception innerException
) : Exception($"The unique constraint '{constraintName}' was violated.", innerException)
{
    public string ConstraintName { get; } =
        string.IsNullOrWhiteSpace(constraintName)
            ? throw new ArgumentException("A constraint name is required.", nameof(constraintName))
            : constraintName;
}
