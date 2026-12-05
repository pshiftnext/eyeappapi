using EyeCamp.Application.Modules.Camps.DTOs;
using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps.Services;

internal static class CampAvailability
{
    internal static async Task EnsureTeamAvailableAsync(
        IEyeCampDbContext dbContext,
        TeamAvailabilityRequest request,
        CancellationToken cancellationToken
    )
    {
        var conflict = await OverlappingAssignments(dbContext, request.Window)
            .AnyAsync(
                assignment =>
                    assignment.TeamId == request.TeamId
                    && (request.IgnoreCampId == null || assignment.CampId != request.IgnoreCampId),
                cancellationToken
            );
        if (conflict)
            throw CampExceptions.TeamScheduleConflict();
    }

    internal static async Task EnsureUsersAvailableAsync(
        IEyeCampDbContext dbContext,
        ITeamLookup teamLookup,
        UserAvailabilityRequest request,
        CancellationToken cancellationToken
    )
    {
        var teamIds = await teamLookup.GetCurrentTeamIdsForUsersAsync(
            request.UserIds,
            cancellationToken
        );
        var conflict = await OverlappingAssignments(dbContext, request.Window)
            .AnyAsync(
                assignment =>
                    teamIds.Contains(assignment.TeamId)
                    && assignment.TeamId != request.IgnoreTeamId,
                cancellationToken
            );
        if (conflict)
            throw CampExceptions.UserScheduleConflict();
    }

    private static IQueryable<CampTeam> OverlappingAssignments(
        IEyeCampDbContext dbContext,
        CampWindow window
    ) =>
        from assignment in dbContext.CampTeams.AsNoTracking()
        join camp in dbContext.Camps.AsNoTracking() on assignment.CampId equals camp.Id
        where
            assignment.UnassignedAt == null
            && CampStatusSets.Live.Contains(camp.Status)
            && camp.StartAt < window.EndAt
            && window.StartAt < camp.EndAt
        select assignment;
}
