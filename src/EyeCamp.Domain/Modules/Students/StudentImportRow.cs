namespace EyeCamp.Domain.Modules.Students;

public enum StudentImportOutcome
{
    /// <summary>No matching student was found; confirmation creates a new student unless excluded.</summary>
    New,

    /// <summary>An existing student matched by school student ID or exact roster data and will be updated unless excluded.</summary>
    Update,

    /// <summary>The roster data already matches an existing student; confirmation makes no change.</summary>
    Unchanged,

    /// <summary>
    /// The row may match an existing student record; other import previews are not checked. Confirmation
    /// creates a new student unless the row is excluded.
    /// </summary>
    PossibleDuplicate,

    /// <summary>The row duplicates an earlier valid workbook row and is skipped during confirmation.</summary>
    DuplicateInFile,

    /// <summary>The row has invalid data or conflicts with existing data and is skipped during confirmation.</summary>
    Rejected,
}

public enum StudentImportStatus
{
    /// <summary>The import preview is available and may be confirmed or discarded.</summary>
    Previewed,

    /// <summary>The import was confirmed and its eligible rows were applied.</summary>
    Confirmed,

    /// <summary>The preview was discarded without applying its rows.</summary>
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

    /// <summary>Gets the identifier of this stored roster row.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the identifier of the import preview that contains this row.</summary>
    public Guid ImportId { get; private set; }

    /// <summary>Gets the source worksheet row number used to identify or exclude this row.</summary>
    public int RowNumber { get; private set; }

    /// <summary>Gets the roster's school-assigned student identifier, if provided.</summary>
    public string? SchoolStudentId { get; private set; }

    /// <summary>Gets the student's name from the roster.</summary>
    public string? FullName { get; private set; }

    /// <summary>Gets the student's class or grade from the roster.</summary>
    public string? Class { get; private set; }

    /// <summary>Gets the student's section from the roster, if provided.</summary>
    public string? Section { get; private set; }

    /// <summary>Gets the student's roll number from the roster, if provided.</summary>
    public string? RollNumber { get; private set; }

    /// <summary>
    /// Gets the row's classification from preview, which confirmation recalculates against current
    /// student records and earlier valid rows in this workbook, not rows in other import previews.
    /// </summary>
    public StudentImportOutcome Outcome { get; private set; }

    /// <summary>Gets the reason code when the row was rejected.</summary>
    public string? ReasonCode { get; private set; }

    /// <summary>
    /// Gets the existing student record matched during preview, when a match was found. Import rows
    /// from other previews are not searched.
    /// </summary>
    public Guid? MatchedStudentId { get; private set; }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Limit(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
