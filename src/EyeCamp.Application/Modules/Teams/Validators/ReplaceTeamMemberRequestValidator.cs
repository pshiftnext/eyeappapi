using EyeCamp.Application.Modules.Teams.DTOs;
using FluentValidation;

namespace EyeCamp.Application.Modules.Teams.Validators;

public sealed class ReplaceTeamMemberRequestValidator : AbstractValidator<ReplaceTeamMemberRequest>
{
    public ReplaceTeamMemberRequestValidator()
    {
        RuleFor(request => request.OutgoingUserId).NotEmpty();
        RuleFor(request => request.IncomingUserId)
            .NotEmpty()
            .NotEqual(request => request.OutgoingUserId);
    }
}
