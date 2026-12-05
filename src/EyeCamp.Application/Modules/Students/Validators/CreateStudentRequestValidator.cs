using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Domain.Modules.Students;
using FluentValidation;

namespace EyeCamp.Application.Modules.Students.Validators;

internal sealed class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(request => request.SchoolId).NotEmpty();
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(Student.FullNameMaxLength);
        RuleFor(request => request.Class).NotEmpty().MaximumLength(Student.ClassMaxLength);
        RuleFor(request => request.Section).MaximumLength(Student.SectionMaxLength);
        RuleFor(request => request.RollNumber).MaximumLength(Student.RollNumberMaxLength);
        RuleFor(request => request.SchoolStudentId).MaximumLength(Student.SchoolStudentIdMaxLength);
    }
}
