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
    private const int MaxTokenAllocationAttempts = 4;

    public async Task<CampTeamResponse> AssignAsync(
        Guid campId,
        AssignTeamRequest request,
        CancellationToken cancellationToken
    )
    {
        var camp = await FindScheduledCampAsync(campId, cancellationToken);
        var team = await FindActiveTeamAsync(request.TeamId, cancellationToken);

        await EnsureTeamNotAlreadyAssignedAsync(camp, team, cancellationToken);

        var memberIds = await GetCurrentMemberIdsAsync(team.Id, cancellationToken);

        await EnsureTeamAndMembersAvailabilityAsync(camp, team, memberIds, cancellationToken);

        return await CreateAssignmentAsync(camp, team, memberIds.Count, cancellationToken);
    }

    public async Task UnassignAsync(Guid campId, Guid teamId, CancellationToken cancellationToken)
    {
        await FindScheduledCampAsync(campId, cancellationToken);

        var assignment = await FindActiveCanoTeamAssignmentAsync(campId, teamId, cancellationToken);

        assignment.Unassign(DateTime.UtcNow);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CampTeamResponse>> ListAsync(
        Guid campId,
        CancellationToken cancellationToken
    )
    {
        await FindCampAsync(campId, cancellationToken);

        var assignments = await GetActiveCampTeamAssignmentsAsync(campId, cancellationToken);

        if (assignments.Length == 0)
            return [];

        var teamIds = assignments.Select(item => item.TeamId).Distinct().ToArray();

        var teams = await teamLookup.GetManyAsync(teamIds, cancellationToken);
        var members = await teamLookup.GetCurrentMemberIdsAsync(teamIds, cancellationToken);

        var teamsById = teams.ToDictionary(team => team.Id);

        return assignments
            .Where(assignment => teamsById.ContainsKey(assignment.TeamId))
            .Select(assignment =>
                ToResponse(
                    assignment,
                    teamsById[assignment.TeamId],
                    members.GetValueOrDefault(assignment.TeamId, []).Count
                )
            )
            .ToArray();
    }

    private async Task<Camp> FindCampAsync(Guid campId, CancellationToken cancellationToken) =>
        await dbContext.Camps.FirstOrDefaultAsync(
            camp => camp.Id == campId && camp.OrganizationId == currentUser.OrganizationId,
            cancellationToken
        ) ?? throw CampExceptions.NotFound();

    private async Task<Camp> FindScheduledCampAsync(
        Guid campId,
        CancellationToken cancellationToken
    )
    {
        var camp = await FindCampAsync(campId, cancellationToken);

        if (camp.Status != CampStatus.Scheduled)
            throw CampExceptions.InvalidStatus();

        return camp;
    }

    private async Task<TeamReference> FindActiveTeamAsync(
        Guid teamId,
        CancellationToken cancellationToken
    )
    {
        var team = await teamLookup.GetAsync(teamId, cancellationToken)
            ?? throw CampExceptions.TeamNotFound();

        if (!team.IsActive)
            throw CampExceptions.TeamInactive();

        return team;
    }

    private async Task EnsureTeamNotAlreadyAssignedAsync(
        Camp camp,
        TeamReference team,
        CancellationToken cancellationToken
    )
    {
        var alreadyAssigned = await dbContext.CampTeams.AnyAsync(
            assignment =>
                assignment.CampId == camp.Id
                && assignment.TeamId == team.Id
                && assignment.UnassignedAt == null,
            cancellationToken
        );

        if (alreadyAssigned)
            throw CampExceptions.TeamAlreadyAssigned();
    }

    private async Task<IReadOnlyCollection<Guid>> GetCurrentMemberIdsAsync(
        Guid teamId,
        CancellationToken cancellationToken
    )
    {
        var members = await teamLookup.GetCurrentMemberIdsAsync([teamId], cancellationToken);

        return members.GetValueOrDefault(teamId, []);
    }

    private async Task EnsureTeamAndMembersAvailabilityAsync(
        Camp camp,
        TeamReference team,
        IReadOnlyCollection<Guid> memberIds,
        CancellationToken cancellationToken
    )
    {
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
    }

    private async Task<CampTeamResponse> CreateAssignmentAsync(
        Camp camp,
        TeamReference team,
        int memberCount,
        CancellationToken cancellationToken
    )
    {
        for (var attempt = 0; attempt < MaxTokenAllocationAttempts; attempt++)
        {
            var assignment = new CampTeam(
                Guid.CreateVersion7(),
                camp.Id,
                team.Id,
                await GetNextTokenLabelAsync(camp.Id, cancellationToken),
                DateTime.UtcNow
            );

            dbContext.CampTeams.Add(assignment);

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);

                return ToResponse(assignment, team, memberCount);
            }
            catch (UniqueConstraintViolationException ex)
                when (ex.ConstraintName == CampTeamConstraintNames.ActiveAssignmentUniqueIndex)
            {
                dbContext.CampTeams.Remove(assignment);
                throw CampExceptions.TeamAlreadyAssigned();
            }
            catch (UniqueConstraintViolationException ex)
                when (ex.ConstraintName == CampTeamConstraintNames.ActiveTokenLabelUniqueIndex)
            {
                dbContext.CampTeams.Remove(assignment);

                if (attempt == MaxTokenAllocationAttempts - 1)
                    throw CampExceptions.TokenLabelUnavailable();
            }
        }

        throw CampExceptions.TokenLabelUnavailable();
    }

    private async Task<string> GetNextTokenLabelAsync(
        Guid campId,
        CancellationToken cancellationToken
    )
    {
        var usedLabels = await dbContext
            .CampTeams.AsNoTracking()
            .Where(assignment => assignment.CampId == campId && assignment.UnassignedAt == null)
            .Select(assignment => assignment.TokenLabel)
            .ToArrayAsync(cancellationToken);

        return CampTokenLabels.NextFree(usedLabels);
    }

    private async Task<CampTeam> FindActiveCanoTeamAssignmentAsync(
        Guid campId,
        Guid teamId,
        CancellationToken cancellationToken
    ) =>
        await dbContext.CampTeams.FirstOrDefaultAsync(
            assignment =>
                assignment.CampId == campId
                && assignment.TeamId == teamId
                && assignment.UnassignedAt == null,
            cancellationToken
        ) ?? throw CampExceptions.AssignmentNotFound();

    private async Task<CampTeam[]> GetActiveCampTeamAssignmentsAsync(
        Guid campId,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .CampTeams.AsNoTracking()
            .Where(assignment => assignment.CampId == campId && assignment.UnassignedAt == null)
            .OrderBy(assignment => assignment.AssignedAt)
            .ToArrayAsync(cancellationToken);

    private static CampTeamResponse ToResponse(
        CampTeam assignment,
        TeamReference team,
        int memberCount
    ) =>
        new(
            team.Id,
            team.Name,
            team.IsActive,
            assignment.AssignedAt,
            assignment.TokenLabel,
            memberCount
        );
}
