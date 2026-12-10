using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.ExaminationStage;
using FluentValidation;
using ClinicalLimitsSet = EyeCamp.Application.Modules.Screening.ClinicalLimits.ClinicalLimits;

namespace EyeCamp.Application.Modules.Screening.Validation;

public sealed class AreaFindingValidator : AbstractValidator<AreaFinding>
{
    public AreaFindingValidator()
    {
        RuleFor(x => x.Area)
            .Must(
                (item, area) =>
                    area is null
                    || ExaminationValueSets
                        .AnteriorAreas.Concat(ExaminationValueSets.FundusAreas)
                        .Any(option => option.Code == area && option.Active)
            )
            .WithMessage("Area code must be active.");
        RuleFor(x => x.Status)
            .Must(code =>
                code is null
                || ExaminationValueSets.ExamStatuses.Any(option =>
                    option.Code == code && option.Active
                )
            )
            .WithMessage("Status code must be active.");
        RuleFor(x => x.Finding).MaximumLength(300);
        RuleFor(x => x.Severity).MaximumLength(100);
        RuleFor(x => x.Location).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(500);
        RuleFor(x => x.Reason).MaximumLength(300);
        RuleFor(x => x)
            .Must(item =>
                item.Status != ExaminationCodes.Nad && item.Status != ExaminationCodes.NotExamined
                || item.Finding is null && item.Severity is null && item.Location is null
            )
            .WithMessage("Finding, Severity and Location must be empty for this status.");
        RuleFor(x => x)
            .Must(item => item.Status == ExaminationCodes.NotExamined || item.Reason is null)
            .WithMessage("Reason is allowed only for not_examined.");
        RuleFor(x => x)
            .Must(item =>
                item.Status != ExaminationCodes.NotExamined
                || !string.IsNullOrWhiteSpace(item.Reason)
            )
            .WithMessage("Reason is required for not_examined.");
    }
}

public sealed class FundusAnnotationValidator : AbstractValidator<FundusAnnotation>
{
    public FundusAnnotationValidator()
    {
        RuleFor(x => x.Markers)
            .Must(markers =>
                markers is null || markers.Count <= ClinicalLimitsSet.FundusMarkersPerEyeMax
            )
            .WithMessage("Markers exceeds the configured maximum.");
        RuleFor(x => x.Note).MaximumLength(500);
        RuleForEach(x => x.Markers)
            .ChildRules(marker =>
            {
                marker
                    .RuleFor(x => x.X)
                    .Must(value => value is null || value is >= 0m and <= 1m)
                    .WithMessage("X must be within 0..1.");
                marker
                    .RuleFor(x => x.Y)
                    .Must(value => value is null || value is >= 0m and <= 1m)
                    .WithMessage("Y must be within 0..1.");
                marker.RuleFor(x => x.Label).MaximumLength(50);
            });
    }
}

public sealed class AnteriorEyeValidator : AbstractValidator<AnteriorEyeData>
{
    public AnteriorEyeValidator(AreaFindingValidator finding)
    {
        RuleFor(x => x.Areas)
            .Must(areas =>
                ExamAreaRules.HasUniqueAllowedAreas(areas, ExaminationCodes.AnteriorAreas)
            )
            .WithMessage("Areas must be valid and unique.");
        RuleForEach(x => x.Areas).SetValidator(finding);
    }
}

public sealed class FundusEyeValidator : AbstractValidator<FundusEyeData>
{
    public FundusEyeValidator(AreaFindingValidator finding, FundusAnnotationValidator annotation)
    {
        RuleFor(x => x.Areas)
            .Must(areas => ExamAreaRules.HasUniqueAllowedAreas(areas, ExaminationCodes.FundusAreas))
            .WithMessage("Areas must be valid and unique.");
        RuleForEach(x => x.Areas).SetValidator(finding);
        RuleFor(x => x.CupDiscRatio)
            .Must(value =>
                value is null
                || value >= ClinicalLimitsSet.CupDiscRatio.Min
                    && value <= ClinicalLimitsSet.CupDiscRatio.Max
                    && (value.Value - ClinicalLimitsSet.CupDiscRatio.Min)
                        % ClinicalLimitsSet.CupDiscRatio.Step
                        == 0m
            )
            .WithMessage("CupDiscRatio must be within configured limits and step.");
        RuleFor(x => x.Annotation).SetValidator(annotation!);
    }
}
