using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Camps;

internal static class CampExceptions
{
    public static BusinessNotFoundException NotFound() =>
        new("camp.not_found", "The camp was not found.");

    public static BusinessNotFoundException SchoolNotFound() =>
        new("camp.school_not_found", "The selected school was not found.");

    public static BusinessConflictException SchoolArchived() =>
        new("camp.school_archived", "A camp cannot be assigned to an archived school.");

    public static BusinessConflictException InvalidStatus() =>
        new("camp.invalid_status", "The camp status does not allow this operation.");

    public static BusinessConflictException FieldNotEditable() =>
        new(
            "camp.field_not_editable",
            "One or more camp fields cannot be changed in its current status."
        );
}
