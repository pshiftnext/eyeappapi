using System.Text;
using System.Text.RegularExpressions;

namespace EyeCamp.Application.Modules.Students;

/// <summary>Builds normalized values used to match student records within a school.</summary>
internal static partial class StudentKeys
{
    /// <summary>
    /// Normalizes text for student-name matching by trimming it, collapsing whitespace, applying
    /// Unicode canonical normalization, and ignoring letter casing.
    /// </summary>
    public static string Normalize(string? value) =>
        WhitespaceRegex()
            .Replace((value ?? string.Empty).Trim(), " ")
            .Normalize(NormalizationForm.FormC)
            .ToUpperInvariant();

    /// <summary>
    /// Normalizes a school-assigned student identifier by trimming it and ignoring letter casing;
    /// returns <see langword="null"/> when the value is empty.
    /// </summary>
    public static string? NormalizeId(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    /// <summary>
    /// Builds a school-scoped duplicate key from normalized name, class, section, and roll number.
    /// A class change therefore produces a different key; a school transfer is checked independently
    /// because callers compare this key only among students in the same school.
    /// </summary>
    /// <remarks>
    /// This key does not identify a person across schools or across import previews. A stable
    /// school-assigned student identifier is matched separately. Archived student records remain
    /// in uniqueness checks, so archiving does not free this key for reuse.
    /// </remarks>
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

    /// <summary>Prefixes normalized text with its length so adjacent key parts remain unambiguous.</summary>
    private static string Encode(string value) => $"{value.Length}:{value}";

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();
}
