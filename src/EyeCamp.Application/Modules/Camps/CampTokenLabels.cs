namespace EyeCamp.Application.Modules.Camps;

internal static class CampTokenLabels
{
    public static string NextFree(IReadOnlyCollection<string> usedLabels)
    {
        var used = usedLabels.ToHashSet(StringComparer.Ordinal);
        for (var index = 0; ; index++)
        {
            var label = ToLabel(index);
            if (!used.Contains(label))
                return label;
        }
    }

    private static string ToLabel(int index)
    {
        var label = string.Empty;
        do
        {
            label = (char)('A' + index % 26) + label;
            index = index / 26 - 1;
        } while (index >= 0);
        if (label.Length > 5)
            throw CampExceptions.TokenLabelUnavailable();
        return label;
    }
}
