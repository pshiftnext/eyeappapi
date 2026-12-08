namespace EyeCamp.Application.Modules.Camps;

public interface ICampLookup
{
    Task<CampWorkContext?> GetWorkContextAsync(
        Guid campId,
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    );
    Task<IReadOnlyCollection<CampWorkContext>> ListInProgressWorkContextsAsync(
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    );
}

public sealed record CampWorkContext(
    Guid CampId,
    string CampName,
    Guid SchoolId,
    Guid TeamId,
    string TokenLabel,
    bool IsInProgress
);
