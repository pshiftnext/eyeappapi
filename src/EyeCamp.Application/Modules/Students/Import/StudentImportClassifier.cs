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
        var result = Classify(CreateContext(row, existing, prior));
        reason = result.Reason;
        match = result.MatchedStudentId;
        return result.Outcome;
    }

    private static ClassificationResult Classify(ClassificationContext context)
    {
        var invalidInput = Validate(context.Row);
        if (invalidInput.HasValue)
            return invalidInput.Value;

        if (IsDuplicateInPriorRows(context))
            return new(StudentImportOutcome.DuplicateInFile);

        var byId = ClassifyBySchoolStudentId(context);
        if (byId.HasValue)
            return byId.Value;

        var byDuplicateKey = ClassifyByDuplicateKey(context);
        if (byDuplicateKey.HasValue)
            return byDuplicateKey.Value;

        return IsPossibleDuplicate(context)
            ? new(StudentImportOutcome.PossibleDuplicate)
            : new(StudentImportOutcome.New);
    }

    private static ClassificationContext CreateContext(
        RosterRow row,
        IReadOnlyCollection<Student> existing,
        IReadOnlyCollection<RosterRow> prior
    ) =>
        new(
            row,
            existing,
            prior,
            StudentKeys.BuildDuplicateKey(row.FullName!, row.Class!, row.Section, row.RollNumber),
            StudentKeys.NormalizeId(row.SchoolStudentId)
        );

    private static ClassificationResult? Validate(RosterRow row)
    {
        if (string.IsNullOrWhiteSpace(row.FullName))
            return Reject("missing_full_name");
        if (string.IsNullOrWhiteSpace(row.Class))
            return Reject("missing_class");
        if (HasValueTooLong(row))
            return Reject("value_too_long");
        return null;
    }

    private static bool HasValueTooLong(RosterRow row) =>
        row.FullName!.Length > Student.FullNameMaxLength
        || row.Class!.Length > Student.ClassMaxLength
        || (row.Section?.Length ?? 0) > Student.SectionMaxLength
        || (row.RollNumber?.Length ?? 0) > Student.RollNumberMaxLength
        || (row.SchoolStudentId?.Length ?? 0) > Student.SchoolStudentIdMaxLength;

    private static bool IsDuplicateInPriorRows(ClassificationContext context) =>
        context.Prior.Any(item =>
            (
                context.SchoolStudentId is not null
                && StudentKeys.NormalizeId(item.SchoolStudentId) == context.SchoolStudentId
            )
            || StudentKeys.BuildDuplicateKey(
                item.FullName ?? "",
                item.Class ?? "",
                item.Section,
                item.RollNumber
            ) == context.DuplicateKey
        );

    private static ClassificationResult? ClassifyBySchoolStudentId(ClassificationContext context)
    {
        if (context.SchoolStudentId is null)
            return null;

        var student = context.Existing.FirstOrDefault(item =>
            StudentKeys.NormalizeId(item.SchoolStudentId) == context.SchoolStudentId
        );
        if (student is null)
            return null;

        if (!student.IsActive)
            return Reject("archived", student.Id);
        if (
            student.DuplicateKey == context.DuplicateKey
            && student.SchoolStudentId == context.SchoolStudentId
        )
            return new(StudentImportOutcome.Unchanged, MatchedStudentId: student.Id);
        if (HasDuplicateKeyConflict(context, student.Id))
            return Reject("duplicate_key_conflict", student.Id);
        return new(StudentImportOutcome.Update, MatchedStudentId: student.Id);
    }

    private static ClassificationResult? ClassifyByDuplicateKey(ClassificationContext context)
    {
        var student = context.Existing.FirstOrDefault(item =>
            item.DuplicateKey == context.DuplicateKey
        );
        if (student is null)
            return null;

        if (!student.IsActive)
            return Reject("archived", student.Id);
        if (context.SchoolStudentId is null)
            return new(StudentImportOutcome.Unchanged, MatchedStudentId: student.Id);
        return student.SchoolStudentId is null
            ? new(StudentImportOutcome.Update, MatchedStudentId: student.Id)
            : Reject("id_conflict", student.Id);
    }

    private static bool HasDuplicateKeyConflict(ClassificationContext context, Guid studentId) =>
        context.Existing.Any(item =>
            item.Id != studentId && item.DuplicateKey == context.DuplicateKey
        )
        || context.Prior.Any(item =>
            StudentKeys.BuildDuplicateKey(
                item.FullName ?? "",
                item.Class ?? "",
                item.Section,
                item.RollNumber
            ) == context.DuplicateKey
        );

    private static bool IsPossibleDuplicate(ClassificationContext context)
    {
        var normalizedName = StudentKeys.Normalize(context.Row.FullName);
        var normalizedClass = StudentKeys.Normalize(context.Row.Class);
        var normalizedSection = StudentKeys.Normalize(context.Row.Section);
        return context.Existing.Any(item =>
                item.IsActive
                && item.NormalizedName == normalizedName
                && StudentKeys.Normalize(item.Class) == normalizedClass
                && StudentKeys.Normalize(item.Section) == normalizedSection
            )
            || context.Prior.Any(item =>
                StudentKeys.Normalize(item.FullName) == normalizedName
                && StudentKeys.Normalize(item.Class) == normalizedClass
                && StudentKeys.Normalize(item.Section) == normalizedSection
            );
    }

    private static ClassificationResult Reject(string code, Guid? matchedStudentId = null) =>
        new(StudentImportOutcome.Rejected, code, matchedStudentId);

    private sealed record ClassificationContext(
        RosterRow Row,
        IReadOnlyCollection<Student> Existing,
        IReadOnlyCollection<RosterRow> Prior,
        string DuplicateKey,
        string? SchoolStudentId
    );

    private readonly record struct ClassificationResult(
        StudentImportOutcome Outcome,
        string? Reason = null,
        Guid? MatchedStudentId = null
    );
}
