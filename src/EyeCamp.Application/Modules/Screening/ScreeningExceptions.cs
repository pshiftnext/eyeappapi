using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Screening;

internal static class ScreeningExceptions
{
    public static BusinessNotFoundException VisitNotFound() =>
        new("screening.visit_not_found", "The visit was not found.");

    public static BusinessConflictException CampNotAvailable() =>
        new("screening.camp_not_available", "The camp is not available for work.");

    public static BusinessNotFoundException StudentNotFound() =>
        new("screening.student_not_found", "The student was not found.");

    public static BusinessConflictException StageSubmitted() =>
        new("screening.stage_submitted", "The submitted stage cannot be edited.");

    public static BusinessConflictException StageNotCurrent() =>
        new("screening.stage_not_current", "The requested stage is not current.");

    public static BusinessConflictException VersionConflict() =>
        new("screening.version_conflict", "The record changed. Refresh it and try again.");

    public static BusinessConflictException TokenUnavailable() =>
        new(
            "screening.token_unavailable",
            "A visit token is temporarily unavailable. Please retry."
        );

    public static BusinessConflictException InvalidStageData() =>
        new("screening.invalid_stage_data", "The registration information is invalid.");

    public static BusinessConflictException ReferralDetailsNotAllowed() =>
        new(
            "screening.referral_details_not_allowed",
            "Referral details require a doctor referral."
        );

    public static BusinessConflictException OptometryCopyUnavailable() =>
        new(
            "screening.optometry_copy_unavailable",
            "Saved optometry data is unavailable for copying."
        );
}
