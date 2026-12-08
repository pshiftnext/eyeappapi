using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Common;

public static class PersistenceExceptions
{
    public static BusinessConflictException VersionConflict() =>
        new(
            "screening.version_conflict",
            "The record is already changed. Refresh it and try again."
        );
}
