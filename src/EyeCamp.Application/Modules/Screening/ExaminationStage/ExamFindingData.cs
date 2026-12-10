namespace EyeCamp.Application.Modules.Screening.ExaminationStage;

public sealed record AreaFinding(
    string? Area = null,
    string? Status = null,
    string? Finding = null,
    string? Severity = null,
    string? Location = null,
    string? Notes = null,
    string? Reason = null
);

public sealed record AnteriorEyeData(IReadOnlyCollection<AreaFinding>? Areas = null);

public sealed record FundusEyeData(
    IReadOnlyCollection<AreaFinding>? Areas = null,
    decimal? CupDiscRatio = null,
    FundusAnnotation? Annotation = null
);

public sealed record FundusAnnotation(
    IReadOnlyCollection<AnnotationMarker>? Markers = null,
    string? Note = null
);

public sealed record AnnotationMarker(decimal? X = null, decimal? Y = null, string? Label = null);
