using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.ExaminationStage;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using FluentValidation;

namespace EyeCamp.Application.Modules.Screening.Validation;

public sealed class ExaminationStageDataValidator : AbstractValidator<ExaminationStageData>
{
    public ExaminationStageDataValidator(AnteriorEyeValidator anterior, FundusEyeValidator fundus)
    {
        RuleFor(x => x.SchemaVersion).Equal(1).WithMessage("SchemaVersion must be supported.");
        RuleFor(x => x.Notes).MaximumLength(1000);
        RuleFor(x => x.Anterior!.Right!)
            .SetValidator(anterior)
            .When(x => x.Anterior?.Right is not null);
        RuleFor(x => x.Anterior!.Left!)
            .SetValidator(anterior)
            .When(x => x.Anterior?.Left is not null);
        RuleFor(x => x.Fundus!.Right!).SetValidator(fundus).When(x => x.Fundus?.Right is not null);
        RuleFor(x => x.Fundus!.Left!).SetValidator(fundus).When(x => x.Fundus?.Left is not null);
        RuleFor(x => x.Diagnosis)
            .ChildRules(diagnosis =>
            {
                diagnosis.RuleFor(x => x!.Primary).MaximumLength(200);
                diagnosis.RuleFor(x => x!.Secondary).MaximumLength(200);
                diagnosis
                    .RuleFor(x => x!.EyeAffected)
                    .Must(code =>
                        code is null
                        || EyeSideValueSet.Values.Any(value => value.Code == code && value.Active)
                    )
                    .WithMessage("EyeAffected code must be active.");
                diagnosis.RuleFor(x => x!.Impression).MaximumLength(1000);
                diagnosis.RuleFor(x => x!.Differential).MaximumLength(500);
                diagnosis.RuleFor(x => x!.NoDiagnosisReason).MaximumLength(300);
                diagnosis.RuleFor(x => x!.Notes).MaximumLength(1000);
                diagnosis
                    .RuleFor(x => x!.ReferralUrgency)
                    .Must(code =>
                        code is null
                        || ExaminationValueSets.ReferralUrgencies.Any(value =>
                            value.Code == code && value.Active
                        )
                    )
                    .WithMessage("ReferralUrgency code must be active.");
                diagnosis
                    .RuleFor(x => x)
                    .Must(value =>
                        value!.ReferralRequired != false || value.ReferralUrgency is null
                    )
                    .WithMessage("ReferralUrgency is not allowed when referral is false.");
            });
    }
}

public sealed class ExaminationStageSubmitValidator : AbstractValidator<ExaminationStageData>
{
    public ExaminationStageSubmitValidator()
    {
        RuleFor(x => x.Review)
            .Must(review =>
                review?.HistoryReviewed == true
                && review.VisionReviewed == true
                && review.RefractionReviewed == true
            )
            .WithMessage(
                "Review.HistoryReviewed, Review.VisionReviewed and Review.RefractionReviewed are required."
            );
        RuleFor(x => x.Anterior)
            .Must(pair =>
                HasCoreAnterior(pair?.Right)
                && HasCoreAnterior(pair?.Left)
                && AreasFollowSubmitRules(pair?.Right?.Areas)
                && AreasFollowSubmitRules(pair?.Left?.Areas)
            )
            .WithMessage("Anterior core areas are required for both eyes.");
        RuleFor(x => x.Fundus)
            .Must(pair =>
                HasCoreFundus(pair?.Right)
                && HasCoreFundus(pair?.Left)
                && AreasFollowSubmitRules(pair?.Right?.Areas)
                && AreasFollowSubmitRules(pair?.Left?.Areas)
            )
            .WithMessage("Fundus core areas are required for both eyes.");
        RuleFor(x => x.Fundus)
            .Must(pair => DiscRatioValid(pair?.Right) && DiscRatioValid(pair?.Left))
            .WithMessage(
                "Fundus.CupDiscRatio is required or must be empty based on optic disc status."
            );
        RuleFor(x => x.Fundus)
            .Must(pair => MarkersValid(pair?.Right) && MarkersValid(pair?.Left))
            .WithMessage("Fundus.Annotation.Markers.Label is required.");
        RuleFor(x => x.Diagnosis)
            .Must(d => !string.IsNullOrWhiteSpace(d?.Impression))
            .WithMessage("Diagnosis.Impression is required.");
        RuleFor(x => x.Diagnosis)
            .Must(d =>
                d is not null
                && (HasText(d.Primary) != HasText(d.NoDiagnosisReason))
                && (!HasText(d.Primary) || HasText(d.EyeAffected))
                && (!HasText(d.Secondary) || HasText(d.Primary))
            )
            .WithMessage(
                "Diagnosis requires a primary diagnosis or a no diagnosis reason, with related fields."
            );
        RuleFor(x => x.Diagnosis)
            .Must(d =>
                d?.ReferralRequired is not null
                && (
                    d.ReferralRequired.Value
                        ? HasText(d.ReferralUrgency)
                        : string.IsNullOrEmpty(d.ReferralUrgency)
                )
            )
            .WithMessage("Diagnosis referral answer and urgency are required.");
    }

    private static bool HasCoreAnterior(AnteriorEyeData? eye) =>
        ExamAreaRules.HasRequiredAreas(eye?.Areas, ExaminationCodes.CoreAnteriorAreas)
        && CoreAreasFollowSubmitRules(eye?.Areas, ExaminationCodes.CoreAnteriorAreas);

    private static bool HasCoreFundus(FundusEyeData? eye) =>
        ExamAreaRules.HasRequiredAreas(eye?.Areas, ExaminationCodes.CoreFundusAreas)
        && CoreAreasFollowSubmitRules(eye?.Areas, ExaminationCodes.CoreFundusAreas);

    private static bool CoreAreasFollowSubmitRules(
        IReadOnlyCollection<AreaFinding>? areas,
        IReadOnlyList<string> core
    ) => core.All(code => ExamAreaRules.Find(areas, code) is not null);

    private static bool AreasFollowSubmitRules(IReadOnlyCollection<AreaFinding>? areas) =>
        areas is not null
        && areas.All(item =>
            HasText(item.Status)
            && (item.Status != ExaminationCodes.Abnormal || HasText(item.Finding))
            && (item.Status != ExaminationCodes.NotExamined || HasText(item.Reason))
        );

    private static bool DiscRatioValid(FundusEyeData? eye) =>
        eye is null
        || (
            ExamAreaRules.Find(eye.Areas, ExaminationCodes.OpticDisc)?.Status
            == ExaminationCodes.NotExamined
                ? eye.CupDiscRatio is null
                : eye.CupDiscRatio is not null
        );

    private static bool MarkersValid(FundusEyeData? eye) =>
        eye?.Annotation?.Markers is null
        || eye.Annotation.Markers.All(marker => HasText(marker.Label));

    private static bool HasText(string? text) => !string.IsNullOrWhiteSpace(text);
}
