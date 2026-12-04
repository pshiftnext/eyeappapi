using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Teams.Exceptions;

internal static class TeamExceptions
{
    public static BusinessConflictException NameConflict() =>
        new("team.name_conflict", "A team with that name already exists.");

    public static BusinessNotFoundException TeamNotFound() =>
        new("team.not_found", "The team was not found.");

    public static BusinessConflictException TeamInactive() =>
        new("team.inactive", "The team is inactive.");

    public static BusinessNotFoundException UserNotFound() =>
        new("team.member_user_not_found", "The user was not found.");

    public static BusinessConflictException UserInactive() =>
        new("team.member_user_inactive", "The user is inactive.");

    public static BusinessConflictException MemberAlreadyExists() =>
        new("team.member_already_exists", "The user is already a member of this team.");

    public static BusinessNotFoundException MemberNotFound() =>
        new("team.member_not_found", "The user is not a member of this team.");
}
