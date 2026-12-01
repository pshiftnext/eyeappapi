namespace EyeCamp.Application.Exceptions;

/// <summary>
/// Represents an expected business failure with a message safe to return to the client.
/// Do not use this type for infrastructure or unexpected errors.
/// </summary>
public class BusinessException(string code, string message) : Exception(message)
{
    public string Code { get; } =
        string.IsNullOrWhiteSpace(code)
            ? throw new ArgumentException("A business error code is required.", nameof(code))
            : code;
}

public sealed class BusinessNotFoundException(string code, string message)
    : BusinessException(code, message) { }

public sealed class BusinessConflictException(string code, string message)
    : BusinessException(code, message) { }

public sealed class BusinessForbiddenException(string code, string message)
    : BusinessException(code, message) { }

public sealed class BusinessUnauthorizedException(string code, string message)
    : BusinessException(code, message) { }
