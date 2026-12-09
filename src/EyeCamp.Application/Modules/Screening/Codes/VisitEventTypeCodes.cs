namespace EyeCamp.Application.Modules.Screening.Codes;

using EyeCamp.Domain.Modules.Screening;

public static class VisitEventTypeCodes
{
    public const string VisitCreated = "visit_created";
    public const string StageSubmitted = "stage_submitted";

    public static string Map(VisitEventType eventType) =>
        eventType switch
        {
            VisitEventType.VisitCreated => VisitCreated,
            VisitEventType.StageSubmitted => StageSubmitted,
            _ => throw new ArgumentOutOfRangeException(nameof(eventType), eventType, null),
        };
}
