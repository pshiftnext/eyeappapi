using EyeCamp.Domain.Modules.Students;

namespace EyeCamp.Application.Modules.Students.Import;

public static class StudentImportCodes
{
    public static string ToCode(StudentImportStatus status) =>
        status switch
        {
            StudentImportStatus.Previewed => "previewed",
            StudentImportStatus.Confirmed => "confirmed",
            _ => "discarded",
        };

    public static string ToCode(StudentImportOutcome outcome) =>
        outcome switch
        {
            StudentImportOutcome.New => "new",
            StudentImportOutcome.Update => "update",
            StudentImportOutcome.Unchanged => "unchanged",
            StudentImportOutcome.PossibleDuplicate => "possible_duplicate",
            StudentImportOutcome.DuplicateInFile => "duplicate_in_file",
            _ => "rejected",
        };

    public static StudentImportStatus ToStatus(string code) =>
        code switch
        {
            "previewed" => StudentImportStatus.Previewed,
            "confirmed" => StudentImportStatus.Confirmed,
            "discarded" => StudentImportStatus.Discarded,
            _ => throw new ArgumentOutOfRangeException(nameof(code)),
        };

    public static StudentImportOutcome ToOutcome(string code) =>
        code switch
        {
            "new" => StudentImportOutcome.New,
            "update" => StudentImportOutcome.Update,
            "unchanged" => StudentImportOutcome.Unchanged,
            "possible_duplicate" => StudentImportOutcome.PossibleDuplicate,
            "duplicate_in_file" => StudentImportOutcome.DuplicateInFile,
            "rejected" => StudentImportOutcome.Rejected,
            _ => throw new ArgumentOutOfRangeException(nameof(code)),
        };
}
