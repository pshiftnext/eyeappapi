namespace EyeCamp.Application.Modules.Screening.Codes;

using EyeCamp.Domain.Modules.Screening;

public static class VisitEventTypeCodes
{
    public const string VisitCreated = "visit_created";
    public const string StageSubmitted = "stage_submitted";
    public const string VisitCompleted = "visit_completed";

    public static string Map(VisitEventType eventType) =>
        eventType switch
        {
            VisitEventType.VisitCreated => VisitCreated,
            VisitEventType.StageSubmitted => StageSubmitted,
            VisitEventType.VisitCompleted => VisitCompleted,
            _ => throw new ArgumentOutOfRangeException(nameof(eventType), eventType, null),
        };
}
