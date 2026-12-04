using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Schools.Exceptions;

internal static class SchoolExceptions
{
    public static BusinessNotFoundException NotFound() =>
        new("school.not_found", "The school was not found.");

    public static BusinessConflictException CodeConflict() =>
        new("school.code_conflict", "A school with that code already exists.");

    public static BusinessConflictException Archived() =>
        new("school.archived", "An archived school cannot be edited or archived again.");
}
