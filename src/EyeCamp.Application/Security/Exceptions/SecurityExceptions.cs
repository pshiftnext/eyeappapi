// Application/Security/SecurityExceptions.cs
using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Security.Exceptions;

public static class SecurityExceptions
{
    public static BusinessUnauthorizedException NotAuthenticated() =>
        new("auth.unauthenticated", "Authentication is required.");

    public static BusinessForbiddenException PermissionDenied() =>
        new("auth.forbidden", "You do not have permission to perform this action.");
}
