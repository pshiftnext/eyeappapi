namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public sealed record AssessmentOption(string Code, string Label, bool Active, int Order);

public static class AssessmentValueSets
{
    public static IReadOnlyCollection<AssessmentOption> Statuses { get; } =
    [
        new("recorded", "Recorded", true, 1),
        new("unable_to_test", "Unable to test", true, 2),
        new("not_performed", "Not performed", true, 3),
    ];
    public static IReadOnlyCollection<AssessmentOption> VisualAcuity { get; } =
    [
        .. new[] { "6", "8", "9", "12", "18", "24", "36", "60" }.Select(
            (n, i) => new AssessmentOption($"snellen_6_{n}", $"6/{n}", true, i + 1)
        ),
        new("counting_fingers", "Counting fingers", true, 9),
        new("hand_movements", "Hand movements", true, 10),
        new("perception_of_light", "Perception of light", true, 11),
        new("no_perception_of_light", "No perception of light", true, 12),
        new("custom", "Custom", true, 13),
    ];
    public static IReadOnlyCollection<AssessmentOption> NearVision { get; } =
    [
        .. new[] { 6, 8, 10, 12, 18, 24, 36, 60 }.Select(
            (n, i) => new AssessmentOption($"n{n}", $"N{n}", true, i + 1)
        ),
        new("custom", "Custom", true, 9),
    ];
    public static IReadOnlyCollection<AssessmentOption> ExistingRxPresence { get; } =
    [
        new("has_existing_rx", "Has existing prescription", true, 1),
        new("no_existing_rx", "No existing prescription", true, 2),
        new("unknown", "Unknown", true, 3),
    ];
}
