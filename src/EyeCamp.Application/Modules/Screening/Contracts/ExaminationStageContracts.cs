using EyeCamp.Application.Modules.Screening.ExaminationStage;

namespace EyeCamp.Application.Modules.Screening.Contracts;

public sealed record SaveExaminationStageRequest(long Version, ExaminationStageData Data);

public sealed record SubmitExaminationStageRequest(long Version);

public sealed record ExaminationStageResponse(
    int Stage,
    string Status,
    ExaminationStageData? Data,
    int SchemaVersion,
    long Version
);

public sealed record DoctorQueueItemResponse(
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
