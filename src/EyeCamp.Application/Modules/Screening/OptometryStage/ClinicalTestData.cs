namespace EyeCamp.Application.Modules.Screening.OptometryStage;

public sealed record CoverTestData(
    string? Status = null,
    string? Reason = null,
    string? Result = null,
    string? Eye = null,
    string? Correction = null,
    decimal? Measurement = null,
    string? Unit = null,
    string? Notes = null
);

public sealed record OcularMotilityData(
    string? Status = null,
    string? Reason = null,
    string? Pattern = null,
    string? OtherPatternNotes = null,
    string? Versions = null,
    string? Ductions = null,
    string? Limitation = null,
    bool? Nystagmus = null,
    bool? Diplopia = null,
    string? Notes = null
);

public sealed record IopEyeData(
    string? Status = null,
    string? Reason = null,
    decimal? ValueMmHg = null,
    string? Method = null,
    TimeOnly? MeasuredTime = null,
    decimal? RepeatValueMmHg = null,
    string? Notes = null
);
