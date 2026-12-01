using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Users.Authentication.Exceptions;

internal static class AuthExceptions
{
    public static BusinessUnauthorizedException InvalidCredentials() =>
        new("auth.invalid_credentials", "Invalid username or password.");

    public static BusinessForbiddenException AccountDeactivated() =>
        new("auth.account_deactivated", "This account has been deactivated.");

    public static BusinessUnauthorizedException Unauthorized() =>
        new("auth.unauthorized", "Authentication is required.");
}
