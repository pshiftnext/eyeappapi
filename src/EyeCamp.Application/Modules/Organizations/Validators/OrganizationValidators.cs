using EyeCamp.Application.Modules.Organizations.DTOs;
using FluentValidation;

namespace EyeCamp.Application.Modules.Organizations.Validators;

public sealed class CreateOrganizationRequestValidator
    : AbstractValidator<CreateOrganizationRequest>
{
    public CreateOrganizationRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateOrganizationRequestValidator
    : AbstractValidator<UpdateOrganizationRequest>
{
    public UpdateOrganizationRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
    }
}
