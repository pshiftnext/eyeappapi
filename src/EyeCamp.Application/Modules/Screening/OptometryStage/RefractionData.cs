namespace EyeCamp.Application.Modules.Screening.OptometryStage;

public sealed record ObjectiveRefractionEyeData(
    string? Status = null,
    string? Reason = null,
    decimal? Sphere = null,
    decimal? Cylinder = null,
    int? Axis = null,
    decimal? NearAdd = null,
    int? WorkingDistanceCm = null,
    string? Method = null,
    bool? Cycloplegic = null,
    string? Notes = null
);

public sealed record SubjectiveRefractionEyeData(
    string? Status = null,
    string? Reason = null,
    decimal? Sphere = null,
    decimal? Cylinder = null,
    int? Axis = null,
    decimal? NearAdd = null,
    VisualAcuityEntry? CorrectedDistanceVa = null,
    NearVisionEntry? CorrectedNearVa = null,
    string? Notes = null
);
