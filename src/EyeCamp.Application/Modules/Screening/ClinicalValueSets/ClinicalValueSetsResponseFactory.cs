using EyeCamp.Application.Modules.Screening.DTOs;

namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

internal static class ClinicalValueSetsResponseFactory
{
    internal static ClinicalValueSetsResponse Create() =>
        new(
            CreateRegistrationValueSets(),
            CreateAssessmentValueSets(),
            CreateCoverTestValueSets(),
            CreateMotilityAndIopValueSets(),
            CreateExaminationValueSets()
        );

    private static RegistrationValueSets CreateRegistrationValueSets() =>
        new(
            ChiefComplaintValueSet.Values,
            EyeSideValueSet.Values,
            ScreeningLimits.MinimumAge,
            ScreeningLimits.MaximumAge
        );

    private static AssessmentValueSetsResponse CreateAssessmentValueSets() =>
        new(
            AssessmentValueSets.Statuses,
            AssessmentValueSets.VisualAcuity,
            AssessmentValueSets.NearVision,
            AssessmentValueSets.ExistingRxPresence
        );

    private static CoverTestValueSetsResponse CreateCoverTestValueSets() =>
        new(
            CoverTestValueSets.Status,
            CoverTestValueSets.Results,
            CoverTestValueSets.Eyes,
            CoverTestValueSets.Corrections,
            CoverTestValueSets.Units
        );

    private static MotilityAndIopValueSetsResponse CreateMotilityAndIopValueSets() =>
        new(
            MotilityAndIopValueSets.MotilityStatus,
            MotilityAndIopValueSets.MotilityPattern,
            MotilityAndIopValueSets.IopMethods
        );

    private static ExaminationValueSetsResponse CreateExaminationValueSets() =>
        new(
            ExaminationValueSets.ExamStatuses,
            ExaminationValueSets.AnteriorAreas,
            ExaminationValueSets.FundusAreas,
            ExaminationValueSets.ReferralUrgencies
        );
}
