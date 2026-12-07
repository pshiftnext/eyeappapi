using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Import.Contracts;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Students;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Students.Import.Services;

public sealed class StudentImportService(
    IEyeCampDbContext db,
    ICurrentUser user,
    ISchoolLookup schools,
    IRosterWorkbook workbook
)
{
    public async Task<Contracts.StudentImportSummaryResponse> ConfirmAsync(
        Guid importId,
        Contracts.ConfirmStudentImportRequest request,
        CancellationToken ct
    )
    {
        var import = await GetPreviewedImportAsync(importId, ct);
        var school = await GetActiveSchoolAsync(import.SchoolId, ct);
        var rows = await LoadImportRowsAsync(importId, ct);
        var existing = await LoadStudentsAsync(import.SchoolId, ct);
        var state = new ConfirmationState(
            school,
            existing,
            request.ExcludeRowNumbers?.ToHashSet() ?? [],
            user.OrganizationId
        );
        ApplyRows(rows, state);
        import.Confirm(user.UserId, DateTime.UtcNow, state.CreatedCount, state.UpdatedCount);
        await SaveConfirmedImportAsync(ct);
        return ToSummaryResponse(
            import,
            school.Name,
            new AppliedCounts(state.CreatedCount, state.UpdatedCount)
        );
    }

    private async Task<StudentImport> GetPreviewedImportAsync(Guid importId, CancellationToken ct)
    {
        var import = await db.StudentImports.FirstOrDefaultAsync(item => item.Id == importId, ct)
            ?? throw StudentImportExceptions.NotFound();
        if (import.Status != StudentImportStatus.Previewed)
            throw StudentImportExceptions.InvalidStatus();
        return import;
    }

    private async Task<SchoolReference> GetActiveSchoolAsync(Guid schoolId, CancellationToken ct)
    {
        var school = await schools.GetAsync(schoolId, ct)
            ?? throw StudentImportExceptions.SchoolNotFound();
        if (!school.IsActive)
            throw StudentImportExceptions.SchoolArchived();
        return school;
    }

    private async Task<StudentImportRow[]> LoadImportRowsAsync(
        Guid importId,
        CancellationToken ct
    ) =>
        await db
            .StudentImportRows.Where(row => row.ImportId == importId)
            .OrderBy(row => row.RowNumber)
            .ToArrayAsync(ct);

    private async Task<Student[]> LoadStudentsAsync(Guid schoolId, CancellationToken ct) =>
        await db.Students.Where(student => student.SchoolId == schoolId).ToArrayAsync(ct);

    private void ApplyRows(IReadOnlyCollection<StudentImportRow> rows, ConfirmationState state)
    {
        foreach (var row in rows)
            ApplyRow(row, state);
    }

    private void ApplyRow(StudentImportRow row, ConfirmationState state)
    {
        var rosterRow = ToRosterRow(row);
        var classification = ClassifyRow(rosterRow, state);
        if (!state.ExcludedRowNumbers.Contains(row.RowNumber))
            ApplyOutcome(classification, state);
        if (classification.Outcome != StudentImportOutcome.Rejected)
            state.PriorRows.Add(rosterRow);
    }

    private static ClassifiedRow ClassifyRow(RosterRow row, ConfirmationState state)
    {
        var outcome = StudentImportClassifier.Classify(
            row,
            state.ExistingStudents,
            state.PriorRows,
            out _,
            out var matchedStudentId
        );
        return new(row, outcome, matchedStudentId);
    }

    private void ApplyOutcome(ClassifiedRow classification, ConfirmationState state)
    {
        if (
            classification.Outcome
            is StudentImportOutcome.New
                or StudentImportOutcome.PossibleDuplicate
        )
        {
            db.Students.Add(
                CreateStudent(classification.Row, state.School.Id, state.OrganizationId)
            );
            state.CreatedCount++;
        }
        else if (
            classification.Outcome == StudentImportOutcome.Update
            && classification.MatchedStudentId.HasValue
        )
        {
            UpdateStudent(classification.Row, classification.MatchedStudentId.Value, state);
        }
    }

    private static void UpdateStudent(RosterRow row, Guid matchedStudentId, ConfirmationState state)
    {
        var student = state.ExistingStudents.First(item => item.Id == matchedStudentId);
        student.Update(
            row.FullName!,
            row.Class!,
            row.Section,
            row.RollNumber,
            StudentKeys.NormalizeId(row.SchoolStudentId),
            StudentKeys.Normalize(row.FullName),
            StudentKeys.BuildDuplicateKey(row.FullName!, row.Class!, row.Section, row.RollNumber)
        );
        state.UpdatedCount++;
    }

    private async Task SaveConfirmedImportAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == StudentConstraintNames.SchoolStudentIdUniqueIndex)
        {
            throw StudentExceptions.SchoolStudentIdConflict();
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == StudentConstraintNames.SchoolDuplicateKeyUniqueIndex)
        {
            throw StudentExceptions.Duplicate();
        }
    }

    private static RosterRow ToRosterRow(StudentImportRow row) =>
        new(
            row.RowNumber,
            row.SchoolStudentId,
            row.FullName,
            row.Class,
            row.Section,
            row.RollNumber
        );

    private static Student CreateStudent(RosterRow row, Guid schoolId, Guid organizationId) =>
        new(
            Guid.CreateVersion7(),
            organizationId,
            schoolId,
            row.FullName!,
            row.Class!,
            row.Section,
            row.RollNumber,
            StudentKeys.NormalizeId(row.SchoolStudentId),
            StudentKeys.Normalize(row.FullName),
            StudentKeys.BuildDuplicateKey(row.FullName!, row.Class!, row.Section, row.RollNumber),
            DateTime.UtcNow
        );

    public async Task DiscardAsync(Guid importId, CancellationToken ct)
    {
        var item = await db.StudentImports.FirstOrDefaultAsync(import => import.Id == importId, ct)
            ?? throw StudentImportExceptions.NotFound();
        if (item.Status != StudentImportStatus.Previewed)
            throw StudentImportExceptions.InvalidStatus();
        item.Discard();
        await db.SaveChangesAsync(ct);
    }

    public Task<byte[]> DownloadTemplateAsync(CancellationToken cancellationToken) =>
        Task.FromResult(workbook.CreateTemplate());

    public async Task<Contracts.StudentImportDetailResponse> GetAsync(
        Guid importId,
        string? outcomeCode,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        var item = await db
            .StudentImports.AsNoTracking()
            .FirstOrDefaultAsync(import => import.Id == importId, ct)
            ?? throw StudentImportExceptions.NotFound();
        var school = await schools.GetAsync(item.SchoolId, ct);
        var query = db.StudentImportRows.AsNoTracking().Where(row => row.ImportId == importId);
        if (!string.IsNullOrWhiteSpace(outcomeCode))
        {
            var outcome = StudentImportCodes.ToOutcome(outcomeCode);
            query = query.Where(row => row.Outcome == outcome);
        }
        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderBy(row => row.RowNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(ct);
        return new(
            ToSummaryResponse(item, school?.Name),
            new PagedResult<Contracts.StudentImportRowResponse>(
                rows.Select(ToRowResponse).ToArray(),
                page,
                pageSize,
                total
            )
        );
    }

    public async Task<PagedResult<Contracts.StudentImportSummaryResponse>> ListAsync(
        Contracts.StudentImportListFilters filters,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        var query = db.StudentImports.AsNoTracking().AsQueryable();
        if (filters.SchoolId.HasValue)
            query = query.Where(item => item.SchoolId == filters.SchoolId.Value);
        if (!string.IsNullOrWhiteSpace(filters.Status))
            query = query.Where(item => item.Status == StudentImportCodes.ToStatus(filters.Status));
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(item => item.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(ct);
        var names = await schools.GetManyAsync(
            items.Select(item => item.SchoolId).Distinct().ToArray(),
            ct
        );
        return new(
            items
                .Select(item =>
                    ToSummaryResponse(item, names.GetValueOrDefault(item.SchoolId)?.Name)
                )
                .ToArray(),
            page,
            pageSize,
            total
        );
    }

    public async Task<Contracts.StudentImportDetailResponse> PreviewAsync(
        Guid schoolId,
        string fileName,
        Stream stream,
        CancellationToken ct
    )
    {
        var school = await GetActiveSchoolAsync(schoolId, ct);
        var roster = ReadWorkbook(fileName, stream);
        var existing = await LoadStudentsForPreviewAsync(schoolId, ct);
        var previewRows = ClassifyRows(roster.Rows, existing);
        var import = new StudentImport(
            user.OrganizationId,
            schoolId,
            Path.GetFileName(fileName),
            user.UserId,
            DateTime.UtcNow,
            previewRows
        );
        var rows = AttachImportId(import.Id, roster.Rows, previewRows);
        await SavePreviewAsync(import, rows, ct);
        return new(
            ToSummaryResponse(import, school.Name),
            new PagedResult<Contracts.StudentImportRowResponse>(
                rows.Select(ToRowResponse).ToArray(),
                1,
                StudentImportLimits.PreviewPageSize,
                rows.Length
            )
        );
    }

    private RosterReadResult ReadWorkbook(string fileName, Stream stream)
    {
        if (
            !string.Equals(Path.GetExtension(fileName), ".xlsx", StringComparison.OrdinalIgnoreCase)
        )
            throw StudentImportExceptions.InvalidFile();
        var result = workbook.ReadRows(stream, StudentImportLimits.MaximumRows);
        if (result.TooManyRows)
            throw StudentImportExceptions.TooManyRows();
        if (!result.IsValid)
            throw StudentImportExceptions.InvalidFile();
        return result;
    }

    private async Task<Student[]> LoadStudentsForPreviewAsync(
        Guid schoolId,
        CancellationToken ct
    ) =>
        await db
            .Students.AsNoTracking()
            .Where(student => student.SchoolId == schoolId)
            .ToArrayAsync(ct);

    private static StudentImportRow[] ClassifyRows(
        IReadOnlyCollection<RosterRow> rows,
        IReadOnlyCollection<Student> existing
    )
    {
        var classified = new List<StudentImportRow>(rows.Count);
        var prior = new List<RosterRow>();
        foreach (var row in rows)
        {
            var importRow = ClassifyRow(row, existing, prior);
            classified.Add(importRow);
            if (importRow.Outcome != StudentImportOutcome.Rejected)
                prior.Add(row);
        }
        return classified.ToArray();
    }

    private static StudentImportRow ClassifyRow(
        RosterRow row,
        IReadOnlyCollection<Student> existing,
        IReadOnlyCollection<RosterRow> prior
    )
    {
        var outcome = StudentImportClassifier.Classify(
            row,
            existing,
            prior,
            out var reason,
            out var matchedStudentId
        );
        return new(
            Guid.Empty,
            row.RowNumber,
            row.SchoolStudentId,
            row.FullName,
            row.Class,
            row.Section,
            row.RollNumber,
            outcome,
            reason,
            matchedStudentId
        );
    }

    private static StudentImportRow[] AttachImportId(
        Guid importId,
        IReadOnlyCollection<RosterRow> rosterRows,
        IReadOnlyList<StudentImportRow> classifiedRows
    ) =>
        rosterRows
            .ToArray()
            .Select(
                (row, index) =>
                    new StudentImportRow(
                        importId,
                        row.RowNumber,
                        row.SchoolStudentId,
                        row.FullName,
                        row.Class,
                        row.Section,
                        row.RollNumber,
                        classifiedRows[index].Outcome,
                        classifiedRows[index].ReasonCode,
                        classifiedRows[index].MatchedStudentId
                    )
            )
            .ToArray();

    private async Task SavePreviewAsync(
        StudentImport import,
        IReadOnlyCollection<StudentImportRow> rows,
        CancellationToken ct
    )
    {
        db.StudentImports.Add(import);
        db.StudentImportRows.AddRange(rows);
        await db.SaveChangesAsync(ct);
    }

    private static Contracts.StudentImportSummaryResponse ToSummaryResponse(
        StudentImport import,
        string? schoolName,
        AppliedCounts? appliedCounts = null
    ) =>
        new(
            import.Id,
            import.SchoolId,
            schoolName,
            import.FileName,
            StudentImportCodes.ToCode(import.Status),
            import.TotalRows,
            import.NewCount,
            import.UpdateCount,
            import.UnchangedCount,
            import.PossibleDuplicateCount,
            import.DuplicateInFileCount,
            import.RejectedCount,
            appliedCounts?.CreatedCount ?? import.AppliedCreatedCount,
            appliedCounts?.UpdatedCount ?? import.AppliedUpdatedCount,
            import.CreatedAt,
            import.ConfirmedAt
        );

    private static Contracts.StudentImportRowResponse ToRowResponse(StudentImportRow row) =>
        new(
            row.RowNumber,
            row.SchoolStudentId,
            row.FullName,
            row.Class,
            row.Section,
            row.RollNumber,
            StudentImportCodes.ToCode(row.Outcome),
            row.ReasonCode,
            row.MatchedStudentId
        );

    private sealed class ConfirmationState(
        SchoolReference school,
        IReadOnlyCollection<Student> existingStudents,
        IReadOnlySet<int> excludedRowNumbers,
        Guid organizationId
    )
    {
        public SchoolReference School { get; } = school;
        public IReadOnlyCollection<Student> ExistingStudents { get; } = existingStudents;
        public IReadOnlySet<int> ExcludedRowNumbers { get; } = excludedRowNumbers;
        public Guid OrganizationId { get; } = organizationId;
        public List<RosterRow> PriorRows { get; } = [];
        public int CreatedCount { get; set; }
        public int UpdatedCount { get; set; }
    }

    private sealed record ClassifiedRow(
        RosterRow Row,
        StudentImportOutcome Outcome,
        Guid? MatchedStudentId
    );

    private readonly record struct AppliedCounts(int CreatedCount, int UpdatedCount);
}
