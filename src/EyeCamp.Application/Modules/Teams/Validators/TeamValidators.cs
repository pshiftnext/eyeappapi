using EyeCamp.Application.Modules.Teams.DTOs;
using EyeCamp.Domain.Modules.Teams;
using FluentValidation;

namespace EyeCamp.Application.Modules.Teams.Validators;

internal static class TeamNameRule
{
    internal static IRuleBuilderOptions<T, string> HasValidTeamName<T>(
        this IRuleBuilder<T, string> ruleBuilder
    ) => ruleBuilder.NotEmpty().MaximumLength(Team.NameMaxLength);
}

internal sealed class CreateTeamRequestValidator : AbstractValidator<CreateTeamRequest>
{
    public CreateTeamRequestValidator() => RuleFor(request => request.Name).HasValidTeamName();
}

internal sealed class UpdateTeamRequestValidator : AbstractValidator<UpdateTeamRequest>
{
    public UpdateTeamRequestValidator() => RuleFor(request => request.Name).HasValidTeamName();
}
