namespace EyeCamp.Application.Modules.Camps;

public interface ICampLookup
{
    Task<AssignedCamp?> GetAssignedCampAsync(
        Guid campId,
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    );
    Task<IReadOnlyCollection<AssignedCamp>> ListInProgressAssignedCampsAsync(
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    );
}

public sealed record AssignedCamp(
    Guid CampId,
    string CampName,
    Guid SchoolId,
    Guid TeamId,
    string TokenLabel,
    bool IsInProgress
);
