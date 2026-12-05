using EyeCamp.Application.Modules.Camps.DTOs;
using EyeCamp.Application.Modules.Camps.Services;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps.Guards;

internal sealed class CampTeamChangeGuard(
    IEyeCampDbContext dbContext,
    ITeamLookup teamLookup,
    IUserLookup userLookup
) : ITeamChangeGuard
{
    public async Task EnsureCanChangeMembersAsync(
        Guid teamId,
        IReadOnlyCollection<Guid> addedUserIds,
        IReadOnlyCollection<Guid> removedUserIds,
        CancellationToken cancellationToken
    )
    {
        var camps = await (
            from assignment in dbContext.CampTeams.AsNoTracking()
            join camp in dbContext.Camps.AsNoTracking() on assignment.CampId equals camp.Id
            where
                assignment.TeamId == teamId
                && assignment.UnassignedAt == null
                && CampStatusSets.Live.Contains(camp.Status)
            select camp
        ).ToArrayAsync(cancellationToken);
        if (camps.Length == 0)
            return;
        foreach (var camp in camps)
            await CampAvailability.EnsureUsersAvailableAsync(
                dbContext,
                teamLookup,
                new UserAvailabilityRequest(
                    addedUserIds,
                    new CampWindow(camp.StartAt, camp.EndAt),
                    teamId
                ),
                cancellationToken
            );
        if (!camps.Any(camp => camp.Status == CampStatus.InProgress))
            return;
        var members = await teamLookup.GetCurrentMemberIdsAsync([teamId], cancellationToken);
        var result = members
            .GetValueOrDefault(teamId, [])
            .Except(removedUserIds)
            .Concat(addedUserIds)
            .Distinct()
            .ToArray();
        await CampStaffing.EnsureTeamCoveredAsync(userLookup, result, cancellationToken);
    }

    public async Task EnsureCanDeactivateAsync(Guid teamId, CancellationToken cancellationToken)
    {
        var inUse = await (
            from assignment in dbContext.CampTeams.AsNoTracking()
            join camp in dbContext.Camps.AsNoTracking() on assignment.CampId equals camp.Id
            where
                assignment.TeamId == teamId
                && assignment.UnassignedAt == null
                && CampStatusSets.Live.Contains(camp.Status)
            select assignment.Id
        ).AnyAsync(cancellationToken);
        if (inUse)
            throw CampExceptions.TeamInUse();
    }
}
