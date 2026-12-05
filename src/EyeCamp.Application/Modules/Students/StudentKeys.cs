using System.Text;
using System.Text.RegularExpressions;

namespace EyeCamp.Application.Modules.Students;

internal static partial class StudentKeys
{
    public static string Normalize(string? value) =>
        WhitespaceRegex()
            .Replace((value ?? string.Empty).Trim(), " ")
            .Normalize(NormalizationForm.FormC)
            .ToUpperInvariant();

    public static string? NormalizeId(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    public static string BuildDuplicateKey(
        string name,
        string @class,
        string? section,
        string? rollNumber
    ) =>
        string.Concat(
            Encode(Normalize(name)),
            Encode(Normalize(@class)),
            Encode(Normalize(section)),
            Encode(Normalize(rollNumber))
        );

    private static string Encode(string value) => $"{value.Length}:{value}";

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();
}
