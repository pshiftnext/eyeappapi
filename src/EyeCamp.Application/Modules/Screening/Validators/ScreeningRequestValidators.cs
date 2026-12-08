using EyeCamp.Application.Modules.Screening.DTOs;
using FluentValidation;

namespace EyeCamp.Application.Modules.Screening.Validators;

public sealed class StartVisitRequestValidator : AbstractValidator<StartVisitRequest>
{
    public StartVisitRequestValidator()
    {
        RuleFor(request => request.CampId).NotEmpty();
        RuleFor(request => request.StudentId).NotEmpty();
        RuleFor(request => request.AgeAtVisit)
            .InclusiveBetween(ScreeningLimits.MinimumAge, ScreeningLimits.MaximumAge);
        RuleFor(request => request.ClassAtVisit).NotEmpty().MaximumLength(50);
        RuleFor(request => request.SectionAtVisit).MaximumLength(50);
    }
}

public sealed class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
{
    public RegisterStudentRequestValidator()
    {
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Class).NotEmpty().MaximumLength(50);
        RuleFor(request => request.Section).MaximumLength(50);
        RuleFor(request => request.RollNumber).MaximumLength(50);
        RuleFor(request => request.SchoolStudentId).MaximumLength(50);
    }
}

public sealed class SaveRegistrationRequestValidator : AbstractValidator<SaveRegistrationRequest>
{
    public SaveRegistrationRequestValidator()
    {
        RuleFor(request => request.Version).GreaterThan(0);
        RuleFor(request => request.Data).NotNull().SetValidator(new RegistrationStageValidator());
    }
}

public sealed class SubmitRegistrationRequestValidator
    : AbstractValidator<SubmitRegistrationRequest>
{
    public SubmitRegistrationRequestValidator() =>
        RuleFor(request => request.Version).GreaterThan(0);
}
