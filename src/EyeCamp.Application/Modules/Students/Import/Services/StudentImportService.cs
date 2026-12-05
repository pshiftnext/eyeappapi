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
        var import = await db.StudentImports.FirstOrDefaultAsync(item => item.Id == importId, ct)
            ?? throw StudentImportExceptions.NotFound();
        if (import.Status != StudentImportStatus.Previewed)
            throw StudentImportExceptions.InvalidStatus();
        var school = await schools.GetAsync(import.SchoolId, ct)
            ?? throw StudentImportExceptions.SchoolNotFound();
        if (!school.IsActive)
            throw StudentImportExceptions.SchoolArchived();
        var excluded = request.ExcludeRowNumbers?.ToHashSet() ?? [];
        var rows = await db
            .StudentImportRows.Where(row => row.ImportId == importId)
            .OrderBy(row => row.RowNumber)
            .ToArrayAsync(ct);
        var existing = await db
            .Students.Where(student => student.SchoolId == import.SchoolId)
            .ToArrayAsync(ct);
        var prior = new List<RosterRow>();
        var created = 0;
        var updated = 0;
        foreach (var row in rows)
        {
            var rosterRow = new RosterRow(
                row.RowNumber,
                row.SchoolStudentId,
                row.FullName,
                row.Class,
                row.Section,
                row.RollNumber
            );
            var outcome = StudentImportClassifier.Classify(
                rosterRow,
                existing,
                prior,
                out _,
                out var matchId
            );
            if (!excluded.Contains(row.RowNumber))
            {
                if (outcome is StudentImportOutcome.New or StudentImportOutcome.PossibleDuplicate)
                {
                    db.Students.Add(CreateStudent(rosterRow, school.Id, user.OrganizationId));
                    created++;
                }
                else if (outcome == StudentImportOutcome.Update && matchId.HasValue)
                {
                    var student = existing.First(item => item.Id == matchId.Value);
                    student.Update(
                        row.FullName!,
                        row.Class!,
                        row.Section,
                        row.RollNumber,
                        StudentKeys.NormalizeId(row.SchoolStudentId),
                        StudentKeys.Normalize(row.FullName),
                        StudentKeys.BuildDuplicateKey(
                            row.FullName!,
                            row.Class!,
                            row.Section,
                            row.RollNumber
                        )
                    );
                    updated++;
                }
            }
            if (outcome != StudentImportOutcome.Rejected)
                prior.Add(rosterRow);
        }
        import.Confirm(user.UserId, DateTime.UtcNow, created, updated);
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
        return new(
            import.Id,
            import.SchoolId,
            school.Name,
            import.FileName,
            StudentImportCodes.ToCode(import.Status),
            import.TotalRows,
            import.NewCount,
            import.UpdateCount,
            import.UnchangedCount,
            import.PossibleDuplicateCount,
            import.DuplicateInFileCount,
            import.RejectedCount,
            created,
            updated,
            import.CreatedAt,
            import.ConfirmedAt
        );
    }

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
        var summary = new Contracts.StudentImportSummaryResponse(
            item.Id,
            item.SchoolId,
            school?.Name,
            item.FileName,
            StudentImportCodes.ToCode(item.Status),
            item.TotalRows,
            item.NewCount,
            item.UpdateCount,
            item.UnchangedCount,
            item.PossibleDuplicateCount,
            item.DuplicateInFileCount,
            item.RejectedCount,
            item.AppliedCreatedCount,
            item.AppliedUpdatedCount,
            item.CreatedAt,
            item.ConfirmedAt
        );
        return new(
            summary,
            new PagedResult<Contracts.StudentImportRowResponse>(
                rows.Select(row => new Contracts.StudentImportRowResponse(
                        row.RowNumber,
                        row.SchoolStudentId,
                        row.FullName,
                        row.Class,
                        row.Section,
                        row.RollNumber,
                        StudentImportCodes.ToCode(row.Outcome),
                        row.ReasonCode,
                        row.MatchedStudentId
                    ))
                    .ToArray(),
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
                .Select(item => new Contracts.StudentImportSummaryResponse(
                    item.Id,
                    item.SchoolId,
                    names.GetValueOrDefault(item.SchoolId)?.Name,
                    item.FileName,
                    StudentImportCodes.ToCode(item.Status),
                    item.TotalRows,
                    item.NewCount,
                    item.UpdateCount,
                    item.UnchangedCount,
                    item.PossibleDuplicateCount,
                    item.DuplicateInFileCount,
                    item.RejectedCount,
                    item.AppliedCreatedCount,
                    item.AppliedUpdatedCount,
                    item.CreatedAt,
                    item.ConfirmedAt
                ))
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
        var school = await schools.GetAsync(schoolId, ct)
            ?? throw StudentImportExceptions.SchoolNotFound();
        if (!school.IsActive)
            throw StudentImportExceptions.SchoolArchived();
        if (
            !string.Equals(Path.GetExtension(fileName), ".xlsx", StringComparison.OrdinalIgnoreCase)
        )
            throw StudentImportExceptions.InvalidFile();
        var read = workbook.ReadRows(stream, StudentImportLimits.MaximumRows);
        if (read.TooManyRows)
            throw StudentImportExceptions.TooManyRows();
        if (!read.IsValid)
            throw StudentImportExceptions.InvalidFile();
        var existing = await db
            .Students.AsNoTracking()
            .Where(student => student.SchoolId == schoolId)
            .ToArrayAsync(ct);
        var entities = new List<StudentImportRow>();
        var prior = new List<RosterRow>();
        foreach (var row in read.Rows)
        {
            var outcome = StudentImportClassifier.Classify(
                row,
                existing,
                prior,
                out var reason,
                out var match
            );
            entities.Add(
                new(
                    Guid.Empty,
                    row.RowNumber,
                    row.SchoolStudentId,
                    row.FullName,
                    row.Class,
                    row.Section,
                    row.RollNumber,
                    outcome,
                    reason,
                    match
                )
            );
            if (outcome != StudentImportOutcome.Rejected)
                prior.Add(row);
        }
        var import = new StudentImport(
            user.OrganizationId,
            schoolId,
            Path.GetFileName(fileName),
            user.UserId,
            DateTime.UtcNow,
            entities
        );
        // Recreate rows with the generated import identifier.
        var rows = read
            .Rows.Select(
                (row, index) =>
                    new StudentImportRow(
                        import.Id,
                        row.RowNumber,
                        row.SchoolStudentId,
                        row.FullName,
                        row.Class,
                        row.Section,
                        row.RollNumber,
                        entities[index].Outcome,
                        entities[index].ReasonCode,
                        entities[index].MatchedStudentId
                    )
            )
            .ToArray();
        db.StudentImports.Add(import);
        db.StudentImportRows.AddRange(rows);
        await db.SaveChangesAsync(ct);
        var summary = new Contracts.StudentImportSummaryResponse(
            import.Id,
            schoolId,
            school.Name,
            import.FileName,
            StudentImportCodes.ToCode(import.Status),
            import.TotalRows,
            import.NewCount,
            import.UpdateCount,
            import.UnchangedCount,
            import.PossibleDuplicateCount,
            import.DuplicateInFileCount,
            import.RejectedCount,
            null,
            null,
            import.CreatedAt,
            null
        );
        return new(
            summary,
            new(
                rows.Select(row => new Contracts.StudentImportRowResponse(
                        row.RowNumber,
                        row.SchoolStudentId,
                        row.FullName,
                        row.Class,
                        row.Section,
                        row.RollNumber,
                        StudentImportCodes.ToCode(row.Outcome),
                        row.ReasonCode,
                        row.MatchedStudentId
                    ))
                    .ToArray(),
                1,
                50,
                rows.Length
            )
        );
    }
}
