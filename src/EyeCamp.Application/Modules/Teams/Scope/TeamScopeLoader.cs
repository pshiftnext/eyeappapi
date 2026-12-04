using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Teams.Scope;

public sealed class TeamScopeLoader(
    IEyeCampDbContext dbContext,
    ICurrentUser currentUser,
    TeamScope teamScope
)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        if (currentUser.HasPermission(TeamPermissions.AccessAllTeams))
        {
            teamScope.Initialize(true, Array.Empty<Guid>());
            return;
        }

        var teamIds = await dbContext
            .TeamMemberships.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(membership =>
                membership.UserId == currentUser.UserId && membership.LeftAt == null
            )
            .Select(membership => membership.TeamId)
            .ToArrayAsync(cancellationToken);

        teamScope.Initialize(false, teamIds);
    }
}
