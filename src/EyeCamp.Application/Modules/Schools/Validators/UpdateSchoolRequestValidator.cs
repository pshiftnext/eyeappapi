using EyeCamp.Application.Modules.Schools.DTOs;
using EyeCamp.Domain.Modules.Schools;
using FluentValidation;

namespace EyeCamp.Application.Modules.Schools.Validators;

internal sealed class UpdateSchoolRequestValidator : AbstractValidator<UpdateSchoolRequest>
{
    public UpdateSchoolRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(School.NameMaxLength);
        RuleFor(request => request.Code).NotEmpty().MaximumLength(School.CodeMaxLength);
        RuleFor(request => request.Address).NotEmpty().MaximumLength(School.AddressMaxLength);
        RuleFor(request => request.ContactPerson)
            .NotEmpty()
            .MaximumLength(School.ContactPersonMaxLength);
        RuleFor(request => request.ContactNumber)
            .NotEmpty()
            .MaximumLength(School.ContactNumberMaxLength);
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(School.EmailMaxLength)
            .EmailAddress()
            .When(request => !string.IsNullOrWhiteSpace(request.Email));
    }
}
