namespace EyeCamp.Application.Modules.Screening.Codes;

using EyeCamp.Domain.Modules.Screening;

public static class VisitStatusCodes
{
    public const string InProgress = "in_progress";
    public const string Completed = "completed";

    public static string Map(VisitStatus status) =>
        status switch
        {
            VisitStatus.InProgress => InProgress,
            VisitStatus.Completed => Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
}
