using EyeCamp.Application.Modules.Screening.ClinicalValueSets;

namespace EyeCamp.Application.Modules.Screening.DTOs;

public sealed record ClinicalValueSetsResponse(
    RegistrationValueSets Registration,
    AssessmentValueSetsResponse Assessments,
    CoverTestValueSetsResponse CoverTests,
    MotilityAndIopValueSetsResponse MotilityAndIop,
    ExaminationValueSetsResponse Examination
);

public sealed record RegistrationValueSets(
    IReadOnlyCollection<ChiefComplaintValue> ChiefComplaints,
    IReadOnlyCollection<EyeSideValue> EyeSides,
    int MinimumAge,
    int MaximumAge
);

public sealed record AssessmentValueSetsResponse(
    IReadOnlyCollection<AssessmentOption> Statuses,
    IReadOnlyCollection<AssessmentOption> VisualAcuity,
    IReadOnlyCollection<AssessmentOption> NearVision,
    IReadOnlyCollection<AssessmentOption> ExistingRxPresence
);

public sealed record CoverTestValueSetsResponse(
    IReadOnlyCollection<AssessmentOption> Statuses,
    IReadOnlyCollection<AssessmentOption> Results,
    IReadOnlyCollection<AssessmentOption> Eyes,
    IReadOnlyCollection<AssessmentOption> Corrections,
    IReadOnlyCollection<AssessmentOption> Units
);

public sealed record MotilityAndIopValueSetsResponse(
    IReadOnlyCollection<AssessmentOption> MotilityStatuses,
    IReadOnlyCollection<AssessmentOption> MotilityPatterns,
    IReadOnlyCollection<AssessmentOption> IopMethods
);

public sealed record ExaminationValueSetsResponse(
    IReadOnlyCollection<AssessmentOption> Statuses,
    IReadOnlyCollection<AssessmentOption> AnteriorAreas,
    IReadOnlyCollection<AssessmentOption> FundusAreas,
    IReadOnlyCollection<AssessmentOption> ReferralUrgencies
);
