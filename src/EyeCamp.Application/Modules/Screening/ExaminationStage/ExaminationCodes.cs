namespace EyeCamp.Application.Modules.Screening.ExaminationStage;

public static class ExaminationCodes
{
    public const string Nad = "nad";
    public const string Abnormal = "abnormal";
    public const string NotExamined = "not_examined";
    public const string Routine = "routine";
    public const string Priority = "priority";
    public const string Urgent = "urgent";
    public const string Immediate = "immediate";
    public static IReadOnlyList<string> AnteriorAreas { get; } =
    [LidsAndAdnexa, LacrimalSystem, Conjunctiva, Cornea, AnteriorChamber, Iris, Pupil, Lens];
    public static IReadOnlyList<string> FundusAreas { get; } =
    [MediaClarity, OpticDisc, Macula, Vessels, BackgroundRetina, PeripheralRetina, Vitreous];
    public static IReadOnlyList<string> CoreAnteriorAreas { get; } =
    [LidsAndAdnexa, Conjunctiva, Cornea, AnteriorChamber, Iris, Pupil, Lens];
    public static IReadOnlyList<string> CoreFundusAreas { get; } = [OpticDisc, Macula];
    public const string LidsAndAdnexa = "lids_and_adnexa";
    public const string LacrimalSystem = "lacrimal_system";
    public const string Conjunctiva = "conjunctiva";
    public const string Cornea = "cornea";
    public const string AnteriorChamber = "anterior_chamber";
    public const string Iris = "iris";
    public const string Pupil = "pupil";
    public const string Lens = "lens";
    public const string MediaClarity = "media_clarity";
    public const string OpticDisc = "optic_disc";
    public const string Macula = "macula";
    public const string Vessels = "vessels";
    public const string BackgroundRetina = "background_retina";
    public const string PeripheralRetina = "peripheral_retina";
    public const string Vitreous = "vitreous";
}
