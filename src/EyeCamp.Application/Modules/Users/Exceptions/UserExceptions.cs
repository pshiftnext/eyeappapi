using EyeCamp.Application.Exceptions;

internal class UserExceptions
{
    public static BusinessConflictException UsernameConflict() =>
        new("user.username_conflict", "That username is already in use.");

    public static BusinessNotFoundException UserNotFound() =>
        new("user.not_found", "The user was not found.");

    public static BusinessException InvalidRole(string code) =>
        new("user.role_invalid", $"The role code '{code}' is not recognized.");
}
