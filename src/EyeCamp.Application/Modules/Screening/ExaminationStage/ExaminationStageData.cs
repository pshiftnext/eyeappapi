using EyeCamp.Application.Modules.Screening.OptometryStage;

namespace EyeCamp.Application.Modules.Screening.ExaminationStage;

public sealed record ExaminationStageData(
    ReviewData? Review = null,
    EyePair<AnteriorEyeData?>? Anterior = null,
    EyePair<FundusEyeData?>? Fundus = null,
    DiagnosisData? Diagnosis = null,
    string? Notes = null,
    int SchemaVersion = 1
);

public sealed record ReviewData(
    bool? HistoryReviewed = null,
    bool? VisionReviewed = null,
    bool? RefractionReviewed = null
);

public sealed record DiagnosisData(
    string? Primary = null,
    string? Secondary = null,
    string? EyeAffected = null,
    string? Impression = null,
    string? Differential = null,
    string? NoDiagnosisReason = null,
    bool? ReferralRequired = null,
    string? ReferralUrgency = null,
    string? Notes = null
);
