using EyeCamp.Application.Modules.Teams.DTOs;
using FluentValidation;

namespace EyeCamp.Application.Modules.Teams.Validators;

internal sealed class AddTeamMemberRequestValidator : AbstractValidator<AddTeamMemberRequest>
{
    public AddTeamMemberRequestValidator() =>
        RuleFor(request => request.UserId).NotEqual(Guid.Empty);
}
