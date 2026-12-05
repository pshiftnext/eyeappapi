using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Import.Contracts;
using EyeCamp.Domain.Modules.Students;

namespace EyeCamp.Application.Modules.Students.Import;

internal static class StudentImportClassifier
{
    public static StudentImportOutcome Classify(
        RosterRow row,
        IReadOnlyCollection<Student> existing,
        IReadOnlyCollection<RosterRow> prior,
        out string? reason,
        out Guid? match
    )
    {
        reason = null;
        match = null;
        if (string.IsNullOrWhiteSpace(row.FullName))
            return Reject("missing_full_name", out reason);
        if (string.IsNullOrWhiteSpace(row.Class))
            return Reject("missing_class", out reason);
        if (
            row.FullName.Length > Student.FullNameMaxLength
            || row.Class.Length > Student.ClassMaxLength
            || (row.Section?.Length ?? 0) > Student.SectionMaxLength
            || (row.RollNumber?.Length ?? 0) > Student.RollNumberMaxLength
            || (row.SchoolStudentId?.Length ?? 0) > Student.SchoolStudentIdMaxLength
        )
            return Reject("value_too_long", out reason);
        var key = StudentKeys.BuildDuplicateKey(
            row.FullName,
            row.Class,
            row.Section,
            row.RollNumber
        );
        var id = StudentKeys.NormalizeId(row.SchoolStudentId);
        if (
            prior.Any(item =>
                (id != null && StudentKeys.NormalizeId(item.SchoolStudentId) == id)
                || StudentKeys.BuildDuplicateKey(
                    item.FullName ?? "",
                    item.Class ?? "",
                    item.Section,
                    item.RollNumber
                ) == key
            )
        )
            return StudentImportOutcome.DuplicateInFile;
        var byId = id is null
            ? null
            : existing.FirstOrDefault(item => StudentKeys.NormalizeId(item.SchoolStudentId) == id);
        if (byId is not null)
        {
            match = byId.Id;
            if (!byId.IsActive)
                return Reject("archived", out reason);
            if (byId.DuplicateKey == key && byId.SchoolStudentId == id)
                return StudentImportOutcome.Unchanged;
            if (
                existing.Any(item => item.Id != byId.Id && item.DuplicateKey == key)
                || prior.Any(item =>
                    StudentKeys.BuildDuplicateKey(
                        item.FullName ?? "",
                        item.Class ?? "",
                        item.Section,
                        item.RollNumber
                    ) == key
                )
            )
                return Reject("duplicate_key_conflict", out reason);
            return StudentImportOutcome.Update;
        }
        var exact = existing.FirstOrDefault(item => item.DuplicateKey == key);
        if (exact is not null)
        {
            match = exact.Id;
            if (!exact.IsActive)
                return Reject("archived", out reason);
            if (id is null)
                return StudentImportOutcome.Unchanged;
            return exact.SchoolStudentId is null
                ? StudentImportOutcome.Update
                : Reject("id_conflict", out reason);
        }
        var possible = existing.FirstOrDefault(item =>
            item.IsActive
            && item.NormalizedName == StudentKeys.Normalize(row.FullName)
            && StudentKeys.Normalize(item.Class) == StudentKeys.Normalize(row.Class)
            && StudentKeys.Normalize(item.Section) == StudentKeys.Normalize(row.Section)
        );
        if (possible is not null)
        {
            match = possible.Id;
            return StudentImportOutcome.PossibleDuplicate;
        }
        if (
            prior.Any(item =>
                StudentKeys.Normalize(item.FullName) == StudentKeys.Normalize(row.FullName)
                && StudentKeys.Normalize(item.Class) == StudentKeys.Normalize(row.Class)
                && StudentKeys.Normalize(item.Section) == StudentKeys.Normalize(row.Section)
            )
        )
            return StudentImportOutcome.PossibleDuplicate;
        return StudentImportOutcome.New;
    }

    private static StudentImportOutcome Reject(string code, out string? reason)
    {
        reason = code;
        return StudentImportOutcome.Rejected;
    }
}
