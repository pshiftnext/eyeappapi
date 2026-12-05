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

    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid SchoolId { get; private set; }
    public string FileName { get; private set; } = null!;
    public StudentImportStatus Status { get; private set; }
    public int TotalRows { get; private set; }
    public int NewCount { get; private set; }
    public int UpdateCount { get; private set; }
    public int UnchangedCount { get; private set; }
    public int PossibleDuplicateCount { get; private set; }
    public int DuplicateInFileCount { get; private set; }
    public int RejectedCount { get; private set; }
    public int? AppliedCreatedCount { get; private set; }
    public int? AppliedUpdatedCount { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid? ConfirmedByUserId { get; private set; }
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
