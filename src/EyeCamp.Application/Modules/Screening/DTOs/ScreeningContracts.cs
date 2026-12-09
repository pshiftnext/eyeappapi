using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Students.Contracts;

namespace EyeCamp.Application.Modules.Screening.DTOs;

public sealed record StartVisitRequest(
    Guid CampId,
    Guid StudentId,
    int AgeAtVisit,
    string ClassAtVisit,
    string? SectionAtVisit
);

public sealed record RegisterStudentRequest(
    string FullName,
    string Class,
    string? Section,
    string? RollNumber,
    string? SchoolStudentId
);

public sealed record SaveRegistrationRequest(long Version, RegistrationStageData Data);

public sealed record SubmitRegistrationRequest(long Version);

public sealed record VisitResponse(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CampId,
    string TokenLabel,
    int TokenNumber,
    string TokenDisplay,
    int AgeAtVisit,
    string ClassAtVisit,
    string? SectionAtVisit,
    int CurrentStage,
    string Status,
    long Version
);

public sealed record VisitStageResponse(
    int Stage,
    string Status,
    RegistrationStageData? Data,
    int SchemaVersion,
    long Version
);

public sealed record VisitEventResponse(
    string Type,
    int? Stage,
    Guid ActorUserId,
    DateTime OccurredAt
);

public sealed record QueueItemResponse(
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

public sealed record AssignedCampResponse(Guid CampId, string CampName, string TokenLabel);

public sealed record StudentIdentityResponse(
    StudentIdentity Identity,
    IReadOnlyCollection<StudentIdentity> PossibleDuplicates
);

public sealed record ClinicalValueSetsResponse(
    IReadOnlyCollection<ChiefComplaintValue> ChiefComplaints,
    IReadOnlyCollection<EyeSideValue> EyeSides,
    int MinimumAge,
    int MaximumAge,
    IReadOnlyCollection<AssessmentOption> AssessmentStatuses,
    IReadOnlyCollection<AssessmentOption> VisualAcuity,
    IReadOnlyCollection<AssessmentOption> NearVision,
    IReadOnlyCollection<AssessmentOption> ExistingRxPresence,
    IReadOnlyCollection<AssessmentOption> CoverTestStatuses,
    IReadOnlyCollection<AssessmentOption> CoverTestResults,
    IReadOnlyCollection<AssessmentOption> CoverTestEyes,
    IReadOnlyCollection<AssessmentOption> CorrectionStates,
    IReadOnlyCollection<AssessmentOption> MeasurementUnits,
    IReadOnlyCollection<AssessmentOption> MotilityStatuses,
    IReadOnlyCollection<AssessmentOption> MotilityPatterns,
    IReadOnlyCollection<AssessmentOption> IopMethods
);

public sealed record VisitDetailResponse(
    VisitResponse Visit,
    VisitStageResponse Stage,
    IReadOnlyCollection<VisitEventResponse> Events
);
