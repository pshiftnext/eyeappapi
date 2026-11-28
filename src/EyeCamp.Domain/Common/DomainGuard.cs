namespace EyeCamp.Domain.Common;

public static class DomainGuard
{
    public static string RequiredText(
        string value,
        string parameterName,
        string? displayName = null
    ) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException(
                $"{displayName ?? parameterName} is required.",
                parameterName
            )
            : value.Trim();
}
