namespace EyeCamp.Application.Modules.Teams.DTOs;

public sealed record AddTeamMemberRequest(Guid UserId);

public sealed record ReplaceTeamMemberRequest(Guid OutgoingUserId, Guid IncomingUserId);

public sealed record TeamMemberResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    bool IsActive,
    DateTime JoinedAt
);
