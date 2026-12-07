using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Teams.DTOs;
using EyeCamp.Application.Modules.Teams.Exceptions;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Teams;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Teams.Services;

public sealed class TeamMembershipService(
    IEyeCampDbContext dbContext,
    IUserLookup userLookup,
    IEnumerable<ITeamChangeGuard> guards
)
{
    public async Task<TeamMembershipResponse> GetMembersAsync(
        Guid teamId,
        CancellationToken cancellationToken
    )
    {
        await FindTeamAsync(teamId, cancellationToken);
        var memberships = await dbContext
            .TeamMemberships.AsNoTracking()
            .Where(membership => membership.TeamId == teamId && membership.LeftAt == null)
            .OrderBy(membership => membership.UserId)
            .ToListAsync(cancellationToken);
        var users = await userLookup.GetSummariesAsync(
            memberships.Select(membership => membership.UserId).Distinct().ToArray(),
            cancellationToken
        );
        var members = memberships
            .Where(membership => users.ContainsKey(membership.UserId))
            .Select(membership => ToResponse(membership, users[membership.UserId]))
            .OrderBy(member => member.LastName)
            .ThenBy(member => member.FirstName)
            .ToArray();
        return new TeamMembershipResponse(teamId, members);
    }

    public async Task<TeamMemberResponse> AddMemberAsync(
        Guid teamId,
        AddTeamMemberRequest request,
        CancellationToken cancellationToken
    )
    {
        var team = await FindTeamAsync(teamId, cancellationToken);
        if (!team.IsActive)
            throw TeamExceptions.TeamInactive();
        var user = await GetActiveUserAsync(request.UserId, cancellationToken);
        await EnsureNotCurrentMemberAsync(teamId, request.UserId, cancellationToken);
        foreach (var guard in guards)
            await guard.EnsureCanChangeMembersAsync(
                teamId,
                [request.UserId],
                [],
                cancellationToken
            );
        var membership = new TeamMembership(
            Guid.NewGuid(),
            teamId,
            request.UserId,
            DateTime.UtcNow
        );
        dbContext.TeamMemberships.Add(membership);
        await SaveWithMembershipConflictHandlingAsync(cancellationToken);
        return ToResponse(membership, user);
    }

    public async Task RemoveMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        await FindTeamAsync(teamId, cancellationToken);
        var membership = await dbContext.TeamMemberships.FirstOrDefaultAsync(
            item => item.TeamId == teamId && item.UserId == userId && item.LeftAt == null,
            cancellationToken
        );
        if (membership is null)
            throw TeamExceptions.MemberNotFound();
        foreach (var guard in guards)
            await guard.EnsureCanChangeMembersAsync(teamId, [], [userId], cancellationToken);
        membership.Leave(DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TeamMemberResponse> ReplaceAsync(
        Guid teamId,
        ReplaceTeamMemberRequest request,
        CancellationToken cancellationToken
    )
    {
        var team = await FindTeamAsync(teamId, cancellationToken);
        if (!team.IsActive)
            throw TeamExceptions.TeamInactive();
        var outgoing = await dbContext.TeamMemberships.FirstOrDefaultAsync(
            item =>
                item.TeamId == teamId
                && item.UserId == request.OutgoingUserId
                && item.LeftAt == null,
            cancellationToken
        ) ?? throw TeamExceptions.MemberNotFound();
        var incoming = await GetActiveUserAsync(request.IncomingUserId, cancellationToken);
        await EnsureNotCurrentMemberAsync(teamId, request.IncomingUserId, cancellationToken);
        foreach (var guard in guards)
            await guard.EnsureCanChangeMembersAsync(
                teamId,
                [request.IncomingUserId],
                [request.OutgoingUserId],
                cancellationToken
            );
        var now = DateTime.UtcNow;
        outgoing.Leave(now);
        var membership = new TeamMembership(Guid.NewGuid(), teamId, request.IncomingUserId, now);
        dbContext.TeamMemberships.Add(membership);
        await SaveWithMembershipConflictHandlingAsync(cancellationToken);
        return ToResponse(membership, incoming);
    }

    private async Task<Team> FindTeamAsync(Guid teamId, CancellationToken cancellationToken)
    {
        return await dbContext.Teams.FirstOrDefaultAsync(
            team => team.Id == teamId,
            cancellationToken
        ) ?? throw TeamExceptions.TeamNotFound();
    }

    private async Task<UserSummary> GetActiveUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var users = await userLookup.GetSummariesAsync([userId], cancellationToken);
        if (!users.TryGetValue(userId, out var user))
            throw TeamExceptions.UserNotFound();
        if (!user.IsActive)
            throw TeamExceptions.UserInactive();
        return user;
    }

    private async Task EnsureNotCurrentMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var exists = await dbContext.TeamMemberships.AnyAsync(
            membership =>
                membership.TeamId == teamId
                && membership.UserId == userId
                && membership.LeftAt == null,
            cancellationToken
        );
        if (exists)
            throw TeamExceptions.MemberAlreadyExists();
    }

    private async Task SaveWithMembershipConflictHandlingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == TeamConstraintNames.CurrentMembershipUniqueIndex)
        {
            throw TeamExceptions.MemberAlreadyExists();
        }
    }

    private static TeamMemberResponse ToResponse(TeamMembership membership, UserSummary user) =>
        new(user.Id, user.FirstName, user.LastName, user.IsActive, membership.JoinedAt);
}
