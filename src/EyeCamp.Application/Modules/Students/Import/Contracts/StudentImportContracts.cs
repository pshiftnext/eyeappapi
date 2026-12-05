using EyeCamp.Application.Common.Models;

namespace EyeCamp.Application.Modules.Students.Import.Contracts;

public sealed record ConfirmStudentImportRequest(
    IReadOnlyCollection<int>? ExcludeRowNumbers = null
);

public sealed record StudentImportSummaryResponse(
    Guid Id,
    Guid SchoolId,
    string? SchoolName,
    string FileName,
    string Status,
    int TotalRows,
    int NewCount,
    int UpdateCount,
    int UnchangedCount,
    int PossibleDuplicateCount,
    int DuplicateInFileCount,
    int RejectedCount,
    int? AppliedCreatedCount,
    int? AppliedUpdatedCount,
    DateTime CreatedAt,
    DateTime? ConfirmedAt
);

public sealed record StudentImportRowResponse(
    int RowNumber,
    string? SchoolStudentId,
    string? FullName,
    string? Class,
    string? Section,
    string? RollNumber,
    string Outcome,
    string? ReasonCode,
    Guid? MatchedStudentId
);

public sealed record StudentImportDetailResponse(
    StudentImportSummaryResponse Summary,
    PagedResult<StudentImportRowResponse> Rows
);

public sealed record StudentImportListFilters(Guid? SchoolId, string? Status);
