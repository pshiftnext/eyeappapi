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

    public static BusinessNotFoundException TeamNotFound() =>
        new("camp.team_not_found", "The team was not found.");

    public static BusinessConflictException TeamInactive() =>
        new("camp.team_inactive", "The team is inactive.");

    public static BusinessConflictException TeamAlreadyAssigned() =>
        new("camp.team_already_assigned", "The team is already assigned to this camp.");

    public static BusinessConflictException TokenLabelUnavailable() =>
        new(
            "camp.token_label_unavailable",
            "A token label is temporarily unavailable. Please retry."
        );

    public static BusinessNotFoundException AssignmentNotFound() =>
        new("camp.assignment_not_found", "The camp assignment was not found.");

    public static BusinessConflictException NoTeamsAssigned() =>
        new(
            "camp.no_teams_assigned",
            "At least one team must be assigned before the camp can start."
        );

    public static BusinessConflictException TeamMissingRoles(IReadOnlyCollection<string> codes) =>
        new(
            "camp.team_missing_roles",
            $"Assigned teams are missing required responsibilities: {string.Join(", ", codes)}."
        );

    public static BusinessConflictException TeamScheduleConflict() =>
        new("camp.team_schedule_conflict", "The team is unavailable during this camp schedule.");

    public static BusinessConflictException UserScheduleConflict() =>
        new(
            "camp.user_schedule_conflict",
            "A team member is unavailable during this camp schedule."
        );

    public static BusinessConflictException TeamInUse() =>
        new("camp.team_in_use", "The team is assigned to an active camp.");
}
