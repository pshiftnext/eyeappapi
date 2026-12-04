namespace EyeCamp.Application.Modules.Camps.Contracts;

public sealed record CreateCampRequest(
    Guid SchoolId,
    string Name,
    DateTime StartAt,
    DateTime EndAt,
    string? Notes
);

public sealed record UpdateCampRequest(
    Guid SchoolId,
    string Name,
    DateTime StartAt,
    DateTime EndAt,
    string? Notes
);

public sealed record CampResponse(
    Guid Id,
    Guid OrganizationId,
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    string Name,
    DateTime StartAt,
    DateTime EndAt,
    string Status,
    string? Notes,
    DateTime? StartedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record CampSummaryResponse(
    Guid Id,
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    string Name,
    DateTime StartAt,
    DateTime EndAt,
    string Status,
    DateTime? StartedAt
);
