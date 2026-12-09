namespace EyeCamp.Application.Modules.Screening.OptometryStage;

public sealed record VisualAcuityEyeData(
    VisualAcuityEntry? Unaided = null,
    VisualAcuityEntry? Presenting = null,
    VisualAcuityEntry? WithGlasses = null,
    VisualAcuityEntry? Pinhole = null,
    NearVisionEntry? Near = null
);

public sealed record VisualAcuityEntry(
    string? Status = null,
    string? Value = null,
    string? CustomText = null,
    string? Reason = null
);

public sealed record NearVisionEntry(
    string? Status = null,
    string? Value = null,
    string? CustomText = null,
    string? Reason = null
);
