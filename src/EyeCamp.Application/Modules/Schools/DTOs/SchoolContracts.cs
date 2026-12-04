namespace EyeCamp.Application.Modules.Schools.DTOs;

public sealed record CreateSchoolRequest(
    string Name,
    string Code,
    string Address,
    string ContactPerson,
    string ContactNumber,
    string? Email
);

public sealed record UpdateSchoolRequest(
    string Name,
    string Code,
    string Address,
    string ContactPerson,
    string ContactNumber,
    string? Email
);

public sealed record SchoolResponse(
    Guid Id,
    Guid OrganizationId,
    string Name,
    string Code,
    string Address,
    string ContactPerson,
    string ContactNumber,
    string? Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record SchoolSummaryResponse(Guid Id, string Name, string Code, bool IsActive);
