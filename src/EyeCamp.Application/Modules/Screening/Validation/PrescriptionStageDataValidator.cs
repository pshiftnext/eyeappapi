using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.PrescriptionStage;
using FluentValidation;

namespace EyeCamp.Application.Modules.Screening.Validation;

public sealed class PrescriptionStageDataValidator : AbstractValidator<PrescriptionStageData>
{
    public PrescriptionStageDataValidator()
    {
        RuleFor(x => x.SchemaVersion).Equal(1);
        RuleFor(x => x.PrescriptionType)
            .Must(code =>
                code is null || PrescriptionTypeValueSet.Values.Any(x => x.Code == code && x.Active)
            );
        RuleFor(x => x.FinalRx!.Right)
            .SetValidator(new FinalRxEyeValidator())
            .When(x => x.FinalRx?.Right is not null);
        RuleFor(x => x.FinalRx!.Left)
            .SetValidator(new FinalRxEyeValidator())
            .When(x => x.FinalRx?.Left is not null);
        RuleFor(x => x.PrescriptionTypeOtherNotes).MaximumLength(300);
        RuleFor(x => x.WearingInstruction).MaximumLength(300);
        RuleFor(x => x.Advice).MaximumLength(1000);
        RuleFor(x => x.Remarks).MaximumLength(1000);
        RuleFor(x => x.Referral!.Facility).MaximumLength(200);
        RuleFor(x => x.Referral!.Specialty).MaximumLength(100);
        RuleFor(x => x.Referral!.Notes).MaximumLength(500);
        RuleFor(x => x)
            .Must(x =>
                x.PrescriptionIssued != false
                || (
                    x.FinalRx is null
                    && x.PupillaryDistance is null
                    && x.PrescriptionType is null
                    && x.PrescriptionTypeOtherNotes is null
                )
            );
        RuleFor(x => x)
            .Must(x =>
                x.PrescriptionType == "other" || string.IsNullOrEmpty(x.PrescriptionTypeOtherNotes)
            );
    }
}

public sealed class FinalRxEyeValidator : AbstractValidator<FinalRxEyeData?>
{
    public FinalRxEyeValidator()
    {
        When(
            x => x is not null,
            () =>
            {
                RuleFor(x => x!.Sphere).InclusiveBetween(-20m, 20m).When(x => x!.Sphere.HasValue);
                RuleFor(x => x!.Cylinder)
                    .InclusiveBetween(-10m, 10m)
                    .When(x => x!.Cylinder.HasValue);
                RuleFor(x => x!.Axis).InclusiveBetween(1, 180).When(x => x!.Axis.HasValue);
                RuleFor(x => x!.Axis).Null().When(x => x!.Cylinder is null or 0m);
                RuleFor(x => x!.PrismDioptres)
                    .InclusiveBetween(0.5m, 20m)
                    .When(x => x!.PrismDioptres.HasValue);
                RuleFor(x => x!.Base)
                    .Must(code =>
                        code is null
                        || PrismBaseValueSet.Values.Any(x => x.Code == code && x.Active)
                    );
                RuleFor(x => x!).Must(x => x.PrismDioptres is null || x.Base is not null);
            }
        );
    }
}

public sealed class PrescriptionStageSubmitValidator : AbstractValidator<PrescriptionStageData>
{
    public PrescriptionStageSubmitValidator()
    {
        RuleFor(x => x.PrescriptionIssued).NotNull();
        RuleFor(x => x.FinalRx)
            .Must(x => x?.Right?.Sphere is not null && x.Left?.Sphere is not null)
            .When(x => x.PrescriptionIssued == true);
        RuleFor(x => x.PupillaryDistance)
            .Must(x =>
                x is not null
                && (
                    x.RightMonocularMm.HasValue
                    || x.LeftMonocularMm.HasValue
                    || x.BinocularMm.HasValue
                )
            )
            .When(x => x.PrescriptionIssued == true);
        RuleFor(x => x.PrescriptionType).NotEmpty().When(x => x.PrescriptionIssued == true);
        RuleFor(x => x.PrescriptionTypeOtherNotes)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .When(x => x.PrescriptionType == "other");
        RuleFor(x => x.FinalRx)
            .Must(x => Pair(x?.Right) && Pair(x?.Left))
            .When(x => x.PrescriptionIssued == true);
    }

    private static bool Pair(FinalRxEyeData? eye) =>
        eye is null || (eye.PrismDioptres is null) == (eye.Base is null);
}

internal static class PrescriptionTypeValueSet
{
    internal static readonly IReadOnlyCollection<PrescriptionValue> Values =
    [
        new("distance", "Distance", true, 1),
        new("near", "Near", true, 2),
        new("bifocal", "Bifocal", true, 3),
        new("progressive", "Progressive", true, 4),
        new("protective", "Protective", true, 5),
        new("other", "Other", true, 6),
    ];
}

internal static class PrismBaseValueSet
{
    internal static readonly IReadOnlyCollection<PrescriptionValue> Values =
    [
        new("base_up", "Base up", true, 1),
        new("base_down", "Base down", true, 2),
        new("base_in", "Base in", true, 3),
        new("base_out", "Base out", true, 4),
    ];
}

internal sealed record PrescriptionValue(string Code, string Label, bool Active, int Order);
