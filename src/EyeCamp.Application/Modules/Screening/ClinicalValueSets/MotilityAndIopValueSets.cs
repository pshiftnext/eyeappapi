namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public static class MotilityAndIopValueSets
{
    public static IReadOnlyCollection<AssessmentOption> MotilityStatus { get; } =
    [
        new("normal", "Normal", true, 1),
        new("abnormal", "Abnormal", true, 2),
        new("unable_to_test", "Unable to test", true, 3),
        new("not_performed", "Not performed", true, 4),
    ];
    public static IReadOnlyCollection<AssessmentOption> MotilityPattern { get; } =
    [
        new("v_pattern", "V pattern", true, 1),
        new("a_pattern", "A pattern", true, 2),
        new("x_pattern", "X pattern", true, 3),
        new("arrow_pattern", "Arrow pattern", true, 4),
        new("other", "Other", true, 5),
    ];
    public static IReadOnlyCollection<AssessmentOption> IopMethods { get; } =
    [
        new("nct", "Non-contact tonometry (NCT)", true, 1),
        new("goldmann", "Goldmann applanation", true, 2),
        new("icare", "iCare rebound", true, 3),
    ];
}
