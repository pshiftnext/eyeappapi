using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Teams.Exceptions;

internal static class TeamExceptions
{
    public static BusinessConflictException NameConflict() =>
        new("team.name_conflict", "A team with that name already exists.");

    public static BusinessNotFoundException TeamNotFound() =>
        new("team.not_found", "The team was not found.");
}
