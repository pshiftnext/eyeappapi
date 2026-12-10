using EyeCamp.Application.Modules.Screening.PrescriptionStage;

namespace EyeCamp.Application.Modules.Screening.Contracts;

public sealed record SavePrescriptionStageRequest(long Version, PrescriptionStageData Data);

public sealed record SubmitPrescriptionStageRequest(long Version);

public sealed record CopyOptometryRequest(bool Confirmed, long Version);

public sealed record DoctorReferralResponse(bool? Required, string? Urgency);

public sealed record PrescriptionStageResponse(
    int Stage,
    string Status,
    PrescriptionStageData? Data,
    int SchemaVersion,
    long Version,
    DoctorReferralResponse DoctorReferral
);

public sealed record PrescriptionQueueItemResponse(
    Guid VisitId,
    Guid StudentId,
    string StudentName,
    string TokenLabel,
    int TokenNumber,
    string TokenDisplay,
    int AgeAtVisit,
    string ClassAtVisit,
    string? SectionAtVisit,
    string State
);
