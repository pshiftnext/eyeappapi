namespace EyeCamp.Application.Modules.Screening.OptometryStage;

public sealed record EyePair<T>(T? Right, T? Left);

public sealed record OptometryStageData(
    EyePair<VisualAcuityEyeData?>? VisualAcuity = null,
    EyePair<ObjectiveRefractionEyeData?>? ObjectiveRefraction = null,
    EyePair<SubjectiveRefractionEyeData?>? SubjectiveRefraction = null,
    ExistingRxData? ExistingRx = null,
    PupillaryDistanceData? PupillaryDistance = null,
    CoverTestData? DistanceCoverTest = null,
    CoverTestData? NearCoverTest = null,
    OcularMotilityData? OcularMotility = null,
    EyePair<IopEyeData?>? Iop = null,
    OptionalTestsData? OptionalTests = null,
    string? AxisOverrideReason = null,
    string? Notes = null,
    int SchemaVersion = 1
);

public sealed record ExistingRxData(
    string? Presence = null,
    ExistingRxEyeData? Right = null,
    ExistingRxEyeData? Left = null,
    string? Notes = null
);

public sealed record ExistingRxEyeData(
    decimal? Sphere = null,
    decimal? Cylinder = null,
    int? Axis = null,
    decimal? NearAdd = null
);

public sealed record PupillaryDistanceData(
    decimal? RightMonocularMm = null,
    decimal? LeftMonocularMm = null,
    decimal? BinocularMm = null
);

public sealed record OptionalTestsData(
    string? ColourVision = null,
    string? Stereopsis = null,
    string? PupilResponse = null,
    string? Other = null
);
