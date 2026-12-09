namespace EyeCamp.Application.Modules.Screening.Codes;

public static class QueueStateCodes
{
    public const string Waiting = "waiting";

    public static string FromData(string? data) =>
        data is null ? Waiting : VisitStatusCodes.InProgress;
}
