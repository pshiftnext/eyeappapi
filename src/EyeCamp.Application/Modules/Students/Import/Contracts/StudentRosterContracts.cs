namespace EyeCamp.Application.Modules.Students.Import.Contracts;

public sealed record RosterRow(
    int RowNumber,
    string? SchoolStudentId,
    string? FullName,
    string? Class,
    string? Section,
    string? RollNumber
);

public sealed record RosterReadResult(
    bool IsValid,
    string? FailureCode,
    IReadOnlyCollection<string> MissingColumns,
    bool TooManyRows,
    IReadOnlyCollection<RosterRow> Rows
);
