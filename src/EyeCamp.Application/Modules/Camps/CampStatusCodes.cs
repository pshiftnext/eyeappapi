using EyeCamp.Domain.Modules.Camps;

namespace EyeCamp.Application.Modules.Camps;

public static class CampStatusCodes
{
    private static readonly IReadOnlyDictionary<CampStatus, string> Codes = new Dictionary<
        CampStatus,
        string
    >
    {
        [CampStatus.Scheduled] = "scheduled",
        [CampStatus.InProgress] = "in_progress",
        [CampStatus.Completed] = "completed",
        [CampStatus.Finalized] = "finalized",
        [CampStatus.Cancelled] = "cancelled",
    };

    private static readonly IReadOnlyDictionary<string, CampStatus> StatusesByCode =
        Codes.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    static CampStatusCodes()
    {
        var missingStatuses = Enum.GetValues<CampStatus>().Except(Codes.Keys).ToArray();
        if (missingStatuses.Length > 0)
        {
            throw new InvalidOperationException(
                $"Camp status codes are missing for: {string.Join(", ", missingStatuses)}."
            );
        }
    }

    public static string Get(CampStatus status) =>
        Codes.TryGetValue(status, out var code)
            ? code
            : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown camp status.");

    public static bool TryParse(string? code, out CampStatus status)
    {
        if (code is not null && StatusesByCode.TryGetValue(code, out status))
            return true;
        status = default;
        return false;
    }

    public static CampStatus ParsePersisted(string code) =>
        TryParse(code, out var status)
            ? status
            : throw new InvalidOperationException($"Unknown camp status code '{code}'.");
}

internal static class CampStatusSets
{
    public static readonly CampStatus[] Live = [CampStatus.Scheduled, CampStatus.InProgress];
}
