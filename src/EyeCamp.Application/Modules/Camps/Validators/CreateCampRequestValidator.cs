using EyeCamp.Application.Modules.Camps.Contracts;
using EyeCamp.Domain.Modules.Camps;
using FluentValidation;

namespace EyeCamp.Application.Modules.Camps.Validators;

internal sealed class CreateCampRequestValidator : AbstractValidator<CreateCampRequest>
{
    public CreateCampRequestValidator()
    {
        RuleFor(request => request.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name => name == name.Trim())
            .WithMessage("Camp name must be trimmed.")
            .MaximumLength(Camp.NameMaxLength);
        RuleFor(request => request.EndAt)
            .GreaterThan(request => request.StartAt)
            .WithMessage("EndAt must be after StartAt.");
        RuleFor(request => request.StartAt).Must(BeUtc).WithMessage("StartAt must be UTC.");
        RuleFor(request => request.EndAt).Must(BeUtc).WithMessage("EndAt must be UTC.");
        RuleFor(request => request.Notes).MaximumLength(Camp.NotesMaxLength);
    }

    private static bool BeUtc(DateTime value) => value.Kind == DateTimeKind.Utc;
}
