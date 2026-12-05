namespace EyeCamp.Application.Modules.Teams;

public interface ITeamChangeGuard
{
    Task EnsureCanChangeMembersAsync(
        Guid teamId,
        IReadOnlyCollection<Guid> addedUserIds,
        IReadOnlyCollection<Guid> removedUserIds,
        CancellationToken cancellationToken
    );
    Task EnsureCanDeactivateAsync(Guid teamId, CancellationToken cancellationToken);
}
