using EyeCamp.Application.Modules.Users.DTOs;
using EyeCamp.Application.Modules.Users.Roles;
using FluentValidation;

namespace EyeCamp.Application.Modules.Users.Validators;

internal sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.LastName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Username).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(request => request.Password).NotEmpty().MinimumLength(8);
        RuleFor(request => request.Roles).NotEmpty();
        RuleFor(request => request.Roles)
            .Must(UserRoleValidation.HaveNoDuplicates)
            .WithMessage("Roles must not contain duplicates.");
        RuleForEach(request => request.Roles)
            .Must(code => RoleCodes.TryParse(code, out _))
            .WithMessage("'{PropertyValue}' is not a recognized role code.");
    }
}

internal sealed class UpdateUserRolesRequestValidator : AbstractValidator<UpdateUserRolesRequest>
{
    public UpdateUserRolesRequestValidator()
    {
        RuleFor(request => request.Roles).NotEmpty();
        RuleFor(request => request.Roles)
            .Must(UserRoleValidation.HaveNoDuplicates)
            .WithMessage("Roles must not contain duplicates.");
        RuleForEach(request => request.Roles)
            .Must(code => RoleCodes.TryParse(code, out _))
            .WithMessage("'{PropertyValue}' is not a recognized role code.");
    }
}

internal static class UserRoleValidation
{
    internal static bool HaveNoDuplicates(IReadOnlyCollection<string> roles) =>
        roles.Distinct(StringComparer.Ordinal).Count() == roles.Count;
}

internal sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.LastName).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Username).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(320);
    }
}
