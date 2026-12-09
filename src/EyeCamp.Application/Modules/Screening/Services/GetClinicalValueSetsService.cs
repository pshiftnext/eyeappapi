using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.DTOs;

namespace EyeCamp.Application.Modules.Screening.Services;

public sealed class GetClinicalValueSetsService
{
    public Task<ClinicalValueSetsResponse> ExecuteAsync(CancellationToken ct) =>
        Task.FromResult(
            new ClinicalValueSetsResponse(
                ChiefComplaintValueSet.Values,
                EyeSideValueSet.Values,
                ScreeningLimits.MinimumAge,
                ScreeningLimits.MaximumAge,
                AssessmentValueSets.Statuses,
                AssessmentValueSets.VisualAcuity,
                AssessmentValueSets.NearVision,
                AssessmentValueSets.ExistingRxPresence,
                CoverTestValueSets.Status,
                CoverTestValueSets.Results,
                CoverTestValueSets.Eyes,
                CoverTestValueSets.Corrections,
                CoverTestValueSets.Units,
                MotilityAndIopValueSets.MotilityStatus,
                MotilityAndIopValueSets.MotilityPattern,
                MotilityAndIopValueSets.IopMethods
            )
        );
}
