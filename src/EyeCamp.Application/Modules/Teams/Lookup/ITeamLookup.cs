namespace EyeCamp.Application.Modules.Teams.Lookup;

public interface ITeamLookup
{
    Task<TeamReference?> GetAsync(Guid teamId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<TeamReference>> GetManyAsync(
        IReadOnlyCollection<Guid> teamIds,
        CancellationToken cancellationToken
    );
    Task<IReadOnlyDictionary<Guid, IReadOnlyCollection<Guid>>> GetCurrentMemberIdsAsync(
        IReadOnlyCollection<Guid> teamIds,
        CancellationToken cancellationToken
    );
    Task<IReadOnlyCollection<Guid>> GetCurrentTeamIdsForUsersAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    );
}
