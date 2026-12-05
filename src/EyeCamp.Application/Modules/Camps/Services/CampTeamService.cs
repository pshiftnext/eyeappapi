using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Camps.Contracts;
using EyeCamp.Application.Modules.Camps.DTOs;
using EyeCamp.Application.Modules.Camps.Services;
using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps;

public sealed class CampTeamService(
    IEyeCampDbContext dbContext,
    ICurrentUser currentUser,
    ITeamLookup teamLookup
)
{
    public async Task<CampTeamResponse> AssignAsync(
        Guid campId,
        AssignTeamRequest request,
        CancellationToken cancellationToken
    )
    {
        var camp = await FindCampAsync(campId, cancellationToken);
        EnsureScheduled(camp);
        var team = await teamLookup.GetAsync(request.TeamId, cancellationToken)
            ?? throw CampExceptions.TeamNotFound();
        if (!team.IsActive)
            throw CampExceptions.TeamInactive();
        var exists = await dbContext.CampTeams.AnyAsync(
            item =>
                item.CampId == campId && item.TeamId == request.TeamId && item.UnassignedAt == null,
            cancellationToken
        );
        if (exists)
            throw CampExceptions.TeamAlreadyAssigned();
        var members = await teamLookup.GetCurrentMemberIdsAsync(
            [request.TeamId],
            cancellationToken
        );
        var memberIds = members.GetValueOrDefault(request.TeamId, []);
        var window = new CampWindow(camp.StartAt, camp.EndAt);
        await CampAvailability.EnsureTeamAvailableAsync(
            dbContext,
            new TeamAvailabilityRequest(team.Id, window, camp.Id),
            cancellationToken
        );
        await CampAvailability.EnsureUsersAvailableAsync(
            dbContext,
            teamLookup,
            new UserAvailabilityRequest(memberIds, window, team.Id),
            cancellationToken
        );
        var assignment = new CampTeam(Guid.NewGuid(), campId, team.Id, DateTime.UtcNow);
        dbContext.CampTeams.Add(assignment);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException ex)
            when (ex.ConstraintName == CampTeamConstraintNames.ActiveAssignmentUniqueIndex)
        {
            throw CampExceptions.TeamAlreadyAssigned();
        }
        return ToResponse(assignment, team, memberIds.Count);
    }

    public async Task UnassignAsync(Guid campId, Guid teamId, CancellationToken cancellationToken)
    {
        var camp = await FindCampAsync(campId, cancellationToken);
        EnsureScheduled(camp);
        var assignment = await dbContext.CampTeams.FirstOrDefaultAsync(
            item => item.CampId == campId && item.TeamId == teamId && item.UnassignedAt == null,
            cancellationToken
        ) ?? throw CampExceptions.AssignmentNotFound();
        assignment.Unassign(DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CampTeamResponse>> ListAsync(
        Guid campId,
        CancellationToken cancellationToken
    )
    {
        await FindCampAsync(campId, cancellationToken);
        var assignments = await dbContext
            .CampTeams.AsNoTracking()
            .Where(item => item.CampId == campId && item.UnassignedAt == null)
            .OrderBy(item => item.AssignedAt)
            .ToArrayAsync(cancellationToken);
        var ids = assignments.Select(item => item.TeamId).Distinct().ToArray();
        var teams = await teamLookup.GetManyAsync(ids, cancellationToken);
        var members = await teamLookup.GetCurrentMemberIdsAsync(ids, cancellationToken);
        return assignments
            .Where(item => teams.Any(team => team.Id == item.TeamId))
            .Select(item =>
                ToResponse(
                    item,
                    teams.First(team => team.Id == item.TeamId),
                    members.GetValueOrDefault(item.TeamId, []).Count
                )
            )
            .ToArray();
    }

    private async Task<Camp> FindCampAsync(Guid id, CancellationToken ct) =>
        await dbContext.Camps.FirstOrDefaultAsync(
            camp => camp.Id == id && camp.OrganizationId == currentUser.OrganizationId,
            ct
        ) ?? throw CampExceptions.NotFound();

    private static void EnsureScheduled(Camp camp)
    {
        if (camp.Status != CampStatus.Scheduled)
            throw CampExceptions.InvalidStatus();
    }

    private static CampTeamResponse ToResponse(
        CampTeam assignment,
        TeamReference team,
        int count
    ) => new(team.Id, team.Name, team.IsActive, assignment.AssignedAt, count);
}
