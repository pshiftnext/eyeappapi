using EyeCamp.Application.Modules.Screening.ClinicalLimits;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using FluentValidation;
using ClinicalLimitValues = EyeCamp.Application.Modules.Screening.ClinicalLimits.ClinicalLimits;

namespace EyeCamp.Application.Modules.Screening.Validation;

public sealed class OptometryStageDataValidator : AbstractValidator<OptometryStageData>
{
    public OptometryStageDataValidator()
    {
        RuleFor(x => x.SchemaVersion).Equal(1).WithMessage("SchemaVersion must be supported.");
        RuleFor(x => x.Notes).MaximumLength(1000).WithMessage("Notes exceeds the maximum length.");
        RuleFor(x => x.AxisOverrideReason)
            .MaximumLength(300)
            .WithMessage("AxisOverrideReason exceeds the maximum length.");
        RuleFor(x => x.ObjectiveRefraction)
            .Must(pair =>
                pair is null
                || InLimit(pair.Right?.Sphere, ClinicalLimitValues.Sphere)
                    && InLimit(pair.Left?.Sphere, ClinicalLimitValues.Sphere)
            )
            .WithMessage("ObjectiveRefraction sphere must be within configured limits and step.");
        RuleFor(x => x.ObjectiveRefraction)
            .Must(pair =>
                pair is null
                || InLimit(pair.Right?.Cylinder, ClinicalLimitValues.Cylinder)
                    && InLimit(pair.Left?.Cylinder, ClinicalLimitValues.Cylinder)
            )
            .WithMessage("ObjectiveRefraction cylinder must be within configured limits and step.");
    }

    private static bool InLimit(decimal? value, NumericLimit limit) =>
        value is null
        || (
            value >= limit.Min
            && value <= limit.Max
            && (limit.Step == 0 || (value.Value - limit.Min) % limit.Step == 0)
        );
}

public sealed class OptometryStageSubmitValidator : AbstractValidator<OptometryStageData>
{
    public OptometryStageSubmitValidator()
    {
        RuleFor(x => x)
            .Must(HasRequiredSubmitData)
            .WithMessage(
                "Required stage 2 assessments must be recorded for both eyes and required tests."
            );
    }

    private static bool HasRequiredSubmitData(OptometryStageData data) =>
        IsRecorded(data.VisualAcuity?.Right?.Unaided)
        && IsRecorded(data.VisualAcuity?.Left?.Unaided)
        && IsRefractionRecorded(data.ObjectiveRefraction?.Right)
        && IsRefractionRecorded(data.ObjectiveRefraction?.Left)
        && data.DistanceCoverTest is not null
        && data.NearCoverTest is not null
        && data.OcularMotility is not null;

    private static bool IsRecorded(VisualAcuityEntry? entry) =>
        entry?.Status == OptometryCodes.Recorded && !string.IsNullOrWhiteSpace(entry.Value);

    private static bool IsRefractionRecorded(ObjectiveRefractionEyeData? entry) =>
        entry?.Status == OptometryCodes.Recorded
        && entry.Sphere.HasValue
        && entry.Cycloplegic.HasValue;
}
