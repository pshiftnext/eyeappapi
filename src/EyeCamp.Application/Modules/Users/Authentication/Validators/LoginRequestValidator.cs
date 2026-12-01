using EyeCamp.Application.Modules.Users.Authentication.DTOs;
using FluentValidation;

namespace EyeCamp.Application.Modules.Users.Authentication.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Username).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Password).NotEmpty().MaximumLength(500);
    }
}
