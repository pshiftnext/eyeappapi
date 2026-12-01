namespace EyeCamp.Application.Modules.Teams.DTOs;

public sealed record CreateTeamRequest(string Name);

public sealed record UpdateTeamRequest(string Name);

public sealed record TeamResponse(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
