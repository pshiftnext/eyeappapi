using EyeCamp.Application.Exceptions;

namespace EyeCamp.Application.Modules.Students.Import;

internal static class StudentImportExceptions
{
    public static BusinessNotFoundException NotFound() =>
        new("student_import.not_found", "Student import was not found.");

    public static BusinessException InvalidFile() =>
        new("student_import.invalid_file", "The roster file is invalid.");

    public static BusinessException TooManyRows() =>
        new("student_import.too_many_rows", "The roster exceeds the maximum row count.");

    public static BusinessConflictException InvalidStatus() =>
        new("student_import.invalid_status", "This import is not in previewed status.");

    public static BusinessNotFoundException SchoolNotFound() =>
        new("student_import.school_not_found", "School was not found.");

    public static BusinessConflictException SchoolArchived() =>
        new("student_import.school_archived", "The school is archived.");
}
