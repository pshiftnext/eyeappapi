namespace EyeCamp.Application.Modules.Screening.Utils;

internal static class TokenFormatter
{
    public static string Format(string label, int number) => $"{label}-{number}";
}
