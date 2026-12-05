using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Students;

internal static class StudentExceptions
{
    public static BusinessNotFoundException NotFound() =>
        new("student.not_found", "Student was not found.");

    public static BusinessConflictException Duplicate() =>
        new("student.duplicate", "A student with these details already exists at this school.");

    public static BusinessConflictException SchoolStudentIdConflict() =>
        new("student.school_student_id_conflict", "A student with this school ID already exists.");

    public static BusinessConflictException Archived() =>
        new("student.archived", "Archived students cannot be changed.");

    public static BusinessNotFoundException SchoolNotFound() =>
        new("student.school_not_found", "School was not found.");

    public static BusinessConflictException SchoolArchived() =>
        new("student.school_archived", "Students cannot be added to an archived school.");
}
