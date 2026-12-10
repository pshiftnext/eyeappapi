namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

using EyeCamp.Application.Modules.Screening.ExaminationStage;

public static class ExaminationValueSets
{
    public static IReadOnlyCollection<AssessmentOption> ExamStatuses { get; } =
    [
        new(ExaminationCodes.Nad, "No abnormality detected", true, 1),
        new(ExaminationCodes.Abnormal, "Abnormal", true, 2),
        new(ExaminationCodes.NotExamined, "Not examined", true, 3),
    ];
    public static IReadOnlyCollection<AssessmentOption> AnteriorAreas { get; } =
        Options([
            (ExaminationCodes.LidsAndAdnexa, "Lids and adnexa"),
            (ExaminationCodes.LacrimalSystem, "Lacrimal system"),
            (ExaminationCodes.Conjunctiva, "Conjunctiva"),
            (ExaminationCodes.Cornea, "Cornea"),
            (ExaminationCodes.AnteriorChamber, "Anterior chamber"),
            (ExaminationCodes.Iris, "Iris"),
            (ExaminationCodes.Pupil, "Pupil"),
            (ExaminationCodes.Lens, "Lens"),
        ]);
    public static IReadOnlyCollection<AssessmentOption> FundusAreas { get; } =
        Options([
            (ExaminationCodes.MediaClarity, "Media clarity"),
            (ExaminationCodes.OpticDisc, "Optic disc"),
            (ExaminationCodes.Macula, "Macula"),
            (ExaminationCodes.Vessels, "Vessels"),
            (ExaminationCodes.BackgroundRetina, "Background retina"),
            (ExaminationCodes.PeripheralRetina, "Peripheral retina"),
            (ExaminationCodes.Vitreous, "Vitreous"),
        ]);
    public static IReadOnlyCollection<AssessmentOption> ReferralUrgencies { get; } =
        Options([
            (ExaminationCodes.Routine, "Routine"),
            (ExaminationCodes.Priority, "Priority"),
            (ExaminationCodes.Urgent, "Urgent"),
            (ExaminationCodes.Immediate, "Immediate"),
        ]);

    private static IReadOnlyCollection<AssessmentOption> Options(
        (string Code, string Label)[] values
    ) =>
        values
            .Select(
                (value, index) => new AssessmentOption(value.Code, value.Label, true, index + 1)
            )
            .ToArray();
}
