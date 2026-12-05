using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps.Services;

internal sealed record CampStaffingDependencies(
    IEyeCampDbContext DbContext,
    ITeamLookup TeamLookup,
    IUserLookup UserLookup
);

internal sealed record CampReadinessRequest(Guid CampId);

internal static class CampStaffing
{
    internal static async Task EnsureReadyToStartAsync(
        CampStaffingDependencies dependencies,
        CampReadinessRequest request,
        CancellationToken cancellationToken
    )
    {
        var teamIds = await dependencies
            .DbContext.CampTeams.AsNoTracking()
            .Where(item => item.CampId == request.CampId && item.UnassignedAt == null)
            .Select(item => item.TeamId)
            .ToArrayAsync(cancellationToken);
        if (teamIds.Length == 0)
            throw CampExceptions.NoTeamsAssigned();
        var teams = await dependencies.TeamLookup.GetManyAsync(teamIds, cancellationToken);
        if (teams.Count != teamIds.Length || teams.Any(team => !team.IsActive))
            throw CampExceptions.TeamInactive();
        var members = await dependencies.TeamLookup.GetCurrentMemberIdsAsync(
            teamIds,
            cancellationToken
        );
        foreach (var teamId in teamIds)
            await EnsureTeamCoveredAsync(
                dependencies.UserLookup,
                members.GetValueOrDefault(teamId, []),
                cancellationToken
            );
    }

    internal static async Task EnsureTeamCoveredAsync(
        IUserLookup userLookup,
        IReadOnlyCollection<Guid> resultingMemberIds,
        CancellationToken cancellationToken
    )
    {
        var users = await userLookup.GetStaffingReferencesAsync(
            resultingMemberIds,
            cancellationToken
        );
        var roles = users
            .Where(member => member.IsActive)
            .SelectMany(member => member.Roles)
            .ToArray();
        var missing = CampStaffingPolicy.GetMissingRoleCodes(roles);
        if (missing.Count > 0)
            throw CampExceptions.TeamMissingRoles(missing);
    }
}
