using EyeCamp.Application.Modules.Camps.Contracts;
using FluentValidation;

namespace EyeCamp.Application.Modules.Camps.Validators;

public sealed class AssignTeamRequestValidator : AbstractValidator<AssignTeamRequest>
{
    public AssignTeamRequestValidator() => RuleFor(request => request.TeamId).NotEmpty();
}
