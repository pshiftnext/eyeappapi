namespace EyeCamp.Domain.Modules.Students;

public sealed class StudentImport
{
    private StudentImport() { }

    public StudentImport(
        Guid organizationId,
        Guid schoolId,
        string fileName,
        Guid userId,
        DateTime createdAt,
        IReadOnlyCollection<StudentImportRow> rows
    )
    {
        Id = Guid.CreateVersion7();
        OrganizationId = organizationId;
        SchoolId = schoolId;
        FileName = fileName;
        CreatedByUserId = userId;
        CreatedAt = createdAt;
        Status = StudentImportStatus.Previewed;
        TotalRows = rows.Count;
        NewCount = rows.Count(row => row.Outcome == StudentImportOutcome.New);
        UpdateCount = rows.Count(row => row.Outcome == StudentImportOutcome.Update);
        UnchangedCount = rows.Count(row => row.Outcome == StudentImportOutcome.Unchanged);
        PossibleDuplicateCount = rows.Count(row =>
            row.Outcome == StudentImportOutcome.PossibleDuplicate
        );
        DuplicateInFileCount = rows.Count(row =>
            row.Outcome == StudentImportOutcome.DuplicateInFile
        );
        RejectedCount = rows.Count(row => row.Outcome == StudentImportOutcome.Rejected);
    }

    /// <summary>Gets the identifier of this import preview.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the organization that owns the school for which the roster was imported.</summary>
    public Guid OrganizationId { get; private set; }

    /// <summary>Gets the school whose students are being previewed for import.</summary>
    public Guid SchoolId { get; private set; }

    /// <summary>Gets the uploaded workbook's file name, without any client-supplied path.</summary>
    public string FileName { get; private set; } = null!;

    /// <summary>Gets whether the preview is awaiting confirmation, confirmed, or discarded.</summary>
    public StudentImportStatus Status { get; private set; }

    /// <summary>Gets the number of roster rows classified during preview.</summary>
    public int TotalRows { get; private set; }

    /// <summary>Gets the number of rows classified as new students during preview.</summary>
    public int NewCount { get; private set; }

    /// <summary>Gets the number of rows classified as updates to existing students during preview.</summary>
    public int UpdateCount { get; private set; }

    /// <summary>Gets the number of rows whose data already matches an existing student.</summary>
    public int UnchangedCount { get; private set; }

    /// <summary>
    /// Gets the number of rows that may match an existing student record. Matching does not inspect
    /// rows in other import previews. If included during confirmation, these rows are created as new students.
    /// </summary>
    public int PossibleDuplicateCount { get; private set; }

    /// <summary>
    /// Gets the number of rows identified as duplicates of an earlier valid row in the workbook.
    /// These rows are skipped during confirmation.
    /// </summary>
    public int DuplicateInFileCount { get; private set; }

    /// <summary>Gets the number of rows rejected during preview; these rows are skipped during confirmation.</summary>
    public int RejectedCount { get; private set; }

    /// <summary>Gets the number of new students actually created when the preview was confirmed.</summary>
    public int? AppliedCreatedCount { get; private set; }

    /// <summary>Gets the number of existing students actually updated when the preview was confirmed.</summary>
    public int? AppliedUpdatedCount { get; private set; }

    /// <summary>Gets the identifier of the user who created the preview.</summary>
    public Guid CreatedByUserId { get; private set; }

    /// <summary>Gets when the preview was created, in UTC.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets the identifier of the user who confirmed the preview, if confirmed.</summary>
    public Guid? ConfirmedByUserId { get; private set; }

    /// <summary>Gets when the preview was confirmed, in UTC, if confirmed.</summary>
    public DateTime? ConfirmedAt { get; private set; }

    public void Confirm(Guid userId, DateTime confirmedAt, int created, int updated)
    {
        if (Status != StudentImportStatus.Previewed)
            throw new InvalidOperationException("Import is not previewed.");
        Status = StudentImportStatus.Confirmed;
        ConfirmedByUserId = userId;
        ConfirmedAt = confirmedAt;
        AppliedCreatedCount = created;
        AppliedUpdatedCount = updated;
    }

    public void Discard()
    {
        if (Status != StudentImportStatus.Previewed)
            throw new InvalidOperationException("Import is not previewed.");
        Status = StudentImportStatus.Discarded;
    }
}
