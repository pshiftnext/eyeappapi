namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public static class CoverTestValueSets
{
    public static IReadOnlyCollection<AssessmentOption> Status { get; } =
    [
        new("nad", "No abnormality detected", true, 1),
        new("abnormal", "Abnormal", true, 2),
        new("unable_to_test", "Unable to test", true, 3),
        new("not_performed", "Not performed", true, 4),
    ];
    public static IReadOnlyCollection<AssessmentOption> Results { get; } =
    [
        .. new[]
        {
            "alternate_exo",
            "alternate_eso",
            "exophoria",
            "esophoria",
            "intermittent_exo",
            "intermittent_eso",
            "hypertropia",
            "hypotropia",
            "exotropia",
            "esotropia",
        }.Select(
            (code, i) =>
                new AssessmentOption(
                    code,
                    string.Join(
                        ' ',
                        code.Split('_').Select(x => char.ToUpperInvariant(x[0]) + x[1..])
                    ),
                    true,
                    i + 1
                )
        ),
    ];
    public static IReadOnlyCollection<AssessmentOption> Eyes { get; } =
    [
        new("od", "Right Eye (OD)", true, 1),
        new("os", "Left Eye (OS)", true, 2),
        new("ou", "Both Eyes (OU)", true, 3),
        new("alternating", "Alternating", true, 4),
        new("not_applicable", "Not applicable", true, 5),
    ];
    public static IReadOnlyCollection<AssessmentOption> Corrections { get; } =
    [
        new("with_correction", "With correction", true, 1),
        new("without_correction", "Without correction", true, 2),
    ];
    public static IReadOnlyCollection<AssessmentOption> Units { get; } =
    [new("prism_dioptres", "Prism dioptres", true, 1), new("degrees", "Degrees", true, 2)];
}
