using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Teams.Services;

internal sealed class TeamLookup(IEyeCampDbContext dbContext) : ITeamLookup
{
    public async Task<TeamReference?> GetAsync(Guid teamId, CancellationToken cancellationToken) =>
        await dbContext
            .Teams.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(team => team.Id == teamId)
            .Select(team => new TeamReference(team.Id, team.Name, team.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyCollection<TeamReference>> GetManyAsync(
        IReadOnlyCollection<Guid> teamIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Teams.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(team => teamIds.Contains(team.Id))
            .Select(team => new TeamReference(team.Id, team.Name, team.IsActive))
            .ToArrayAsync(cancellationToken);

    public async Task<
        IReadOnlyDictionary<Guid, IReadOnlyCollection<Guid>>
    > GetCurrentMemberIdsAsync(
        IReadOnlyCollection<Guid> teamIds,
        CancellationToken cancellationToken
    )
    {
        var members = await dbContext
            .TeamMemberships.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(membership => teamIds.Contains(membership.TeamId) && membership.LeftAt == null)
            .Select(membership => new { membership.TeamId, membership.UserId })
            .ToArrayAsync(cancellationToken);
        return members
            .GroupBy(member => member.TeamId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyCollection<Guid>)group.Select(member => member.UserId).ToArray()
            );
    }

    public async Task<IReadOnlyCollection<Guid>> GetCurrentTeamIdsForUsersAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .TeamMemberships.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(membership => userIds.Contains(membership.UserId) && membership.LeftAt == null)
            .Select(membership => membership.TeamId)
            .Distinct()
            .ToArrayAsync(cancellationToken);
}
