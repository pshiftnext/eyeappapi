namespace EyeCamp.Application.Modules.Camps.Contracts;

public sealed record AssignTeamRequest(Guid TeamId);

public sealed record CampTeamResponse(
    Guid TeamId,
    string TeamName,
    bool IsActive,
    DateTime AssignedAt,
    int MemberCount
);
