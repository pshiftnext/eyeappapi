using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using FluentValidation;

namespace EyeCamp.Application.Modules.Screening.Validators;

public sealed class RegistrationStageValidator : AbstractValidator<RegistrationStageData>
{
    public RegistrationStageValidator()
    {
        RuleFor(data => data.OtherText).MaximumLength(500);
        RuleFor(data => data.Duration).MaximumLength(100);
        RuleFor(data => data.Notes).MaximumLength(1000);
        RuleFor(data => data.HistoryNotes).MaximumLength(4000);
        RuleFor(data => data.EyeAffected)
            .Must(value =>
                value is null
                || EyeSideValueSet.Values.Any(side => side.Active && side.Code == value)
            );
        RuleFor(data => data).Must(data => !data.Nad || data.Complaints is null or { Count: 0 });
        RuleFor(data => data)
            .Must(data =>
                data.OtherText is null || data.Complaints?.Any(item => item.Code == "other") == true
            );
        RuleFor(data => data)
            .Must(data =>
                data.Complaints is null
                || data.Complaints.Select(item => item.Code).Distinct().Count()
                    == data.Complaints.Count
            );
        RuleForEach(data => data.Complaints)
            .Must(item =>
                ChiefComplaintValueSet.Values.Any(value => value.Active && value.Code == item.Code)
            );
    }
}

public sealed class RegistrationStageSubmitValidator : AbstractValidator<RegistrationStageData>
{
    public RegistrationStageSubmitValidator()
    {
        RuleFor(data => data).Must(data => data.Nad || data.Complaints is { Count: > 0 });
        RuleFor(data => data.OtherText)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .When(data => data.Complaints?.Any(item => item.Code == "other") == true);
    }
}
