using EyeCamp.Application.Modules.Screening.OptometryStage;

namespace EyeCamp.Application.Modules.Screening.Contracts;

public sealed record SaveOptometryStageRequest(long Version, OptometryStageData Data);

public sealed record SubmitOptometryStageRequest(long Version);

public sealed record OptometryStageResponse(
    int Stage,
    string Status,
    OptometryStageData? Data,
    int SchemaVersion,
    long Version
);

public sealed record VisionQueueItemResponse(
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
