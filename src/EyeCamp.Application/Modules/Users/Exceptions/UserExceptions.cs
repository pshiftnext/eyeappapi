using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Users.Exceptions;

internal static class UserExceptions
{
    public static BusinessConflictException UsernameConflict() =>
        new("user.username_conflict", "That username is already in use.");

    public static BusinessConflictException LastOrganizationAdministrator() =>
        new(
            "user.last_organization_administrator",
            "At least one active Organization Administrator must remain."
        );

    public static BusinessNotFoundException UserNotFound() =>
        new("user.not_found", "The user was not found.");

    public static BusinessException InvalidRole(string code) =>
        new("user.role_invalid", $"The role code '{code}' is not recognized.");
}
