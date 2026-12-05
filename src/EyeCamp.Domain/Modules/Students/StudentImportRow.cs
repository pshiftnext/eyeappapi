namespace EyeCamp.Domain.Modules.Students;

public enum StudentImportOutcome
{
    New,
    Update,
    Unchanged,
    PossibleDuplicate,
    DuplicateInFile,
    Rejected,
}

public enum StudentImportStatus
{
    Previewed,
    Confirmed,
    Discarded,
}

public sealed class StudentImportRow
{
    private StudentImportRow() { }

    public StudentImportRow(
        Guid importId,
        int rowNumber,
        string? schoolStudentId,
        string? fullName,
        string? @class,
        string? section,
        string? rollNumber,
        StudentImportOutcome outcome,
        string? reasonCode = null,
        Guid? matchedStudentId = null
    )
    {
        Id = Guid.CreateVersion7();
        ImportId = importId;
        RowNumber = rowNumber;
        SchoolStudentId = Limit(Trim(schoolStudentId), Student.SchoolStudentIdMaxLength);
        FullName = Limit(Trim(fullName), Student.FullNameMaxLength);
        Class = Limit(Trim(@class), Student.ClassMaxLength);
        Section = Limit(Trim(section), Student.SectionMaxLength);
        RollNumber = Limit(Trim(rollNumber), Student.RollNumberMaxLength);
        Outcome = outcome;
        ReasonCode = reasonCode;
        MatchedStudentId = matchedStudentId;
    }

    public Guid Id { get; private set; }
    public Guid ImportId { get; private set; }
    public int RowNumber { get; private set; }
    public string? SchoolStudentId { get; private set; }
    public string? FullName { get; private set; }
    public string? Class { get; private set; }
    public string? Section { get; private set; }
    public string? RollNumber { get; private set; }
    public StudentImportOutcome Outcome { get; private set; }
    public string? ReasonCode { get; private set; }
    public Guid? MatchedStudentId { get; private set; }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Limit(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
