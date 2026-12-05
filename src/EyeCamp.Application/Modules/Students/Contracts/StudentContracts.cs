namespace EyeCamp.Application.Modules.Students.Contracts;

public sealed record CreateStudentRequest(
    Guid SchoolId,
    string FullName,
    string Class,
    string? Section,
    string? RollNumber
);

public sealed record UpdateStudentRequest(
    string FullName,
    string Class,
    string? Section,
    string? RollNumber
);

public sealed record StudentResponse(
    Guid Id,
    Guid OrganizationId,
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    string FullName,
    string Class,
    string? Section,
    string? RollNumber,
    string NormalizedName,
    string DuplicateKey,
    bool IsActive,
    long Version,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record StudentSummaryResponse(
    Guid Id,
    string FullName,
    string Class,
    string? Section,
    string? RollNumber,
    bool IsActive
);

public sealed record StudentSaveResponse(
    StudentResponse Student,
    IReadOnlyList<StudentSummaryResponse> PossibleDuplicates
);
