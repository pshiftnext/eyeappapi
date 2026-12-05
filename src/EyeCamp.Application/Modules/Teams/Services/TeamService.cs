using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Teams.DTOs;
using EyeCamp.Application.Modules.Teams.Exceptions;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Teams;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Teams.Services;

public sealed class TeamService(
    IEyeCampDbContext dbContext,
    ICurrentUser currentUser,
    IEnumerable<ITeamChangeGuard> guards
)
{
    public async Task<TeamResponse> CreateAsync(
        CreateTeamRequest request,
        CancellationToken cancellationToken
    )
    {
        var name = request.Name.Trim();
        await EnsureNameAvailableAsync(name, null, cancellationToken);
        var team = new Team(Guid.NewGuid(), currentUser.OrganizationId, name, DateTime.UtcNow);
        dbContext.Teams.Add(team);
        await SaveWithNameConflictHandlingAsync(cancellationToken);
        return ToResponse(team);
    }

    public async Task<PagedResult<TeamResponse>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var teams = dbContext.Teams.AsNoTracking();
        var totalCount = await teams.CountAsync(cancellationToken);
        var items = await teams
            .OrderBy(team => team.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<TeamResponse>(
            items.Select(ToResponse).ToArray(),
            page,
            pageSize,
            totalCount
        );
    }

    public async Task<TeamResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var team = await FindTeamForReadAsync(id, cancellationToken);
        return ToResponse(team);
    }

    public async Task<TeamResponse> UpdateAsync(
        Guid id,
        UpdateTeamRequest request,
        CancellationToken cancellationToken
    )
    {
        var team = await FindTeamForUpdateAsync(id, cancellationToken);
        var name = request.Name.Trim();
        await EnsureNameAvailableAsync(name, id, cancellationToken);
        team.Rename(name);
        await SaveWithNameConflictHandlingAsync(cancellationToken);
        return ToResponse(team);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var team = await FindTeamForUpdateAsync(id, cancellationToken);
        foreach (var guard in guards)
            await guard.EnsureCanDeactivateAsync(id, cancellationToken);
        team.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Team> FindTeamForReadAsync(Guid id, CancellationToken cancellationToken)
    {
        var team = await dbContext
            .Teams.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);
        return team ?? throw TeamExceptions.TeamNotFound();
    }

    private async Task<Team> FindTeamForUpdateAsync(Guid id, CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams.FirstOrDefaultAsync(
            existing => existing.Id == id,
            cancellationToken
        );
        return team ?? throw TeamExceptions.TeamNotFound();
    }

    private async Task EnsureNameAvailableAsync(
        string name,
        Guid? excludedId,
        CancellationToken cancellationToken
    )
    {
        var conflict = await dbContext
            .Teams.IgnoreQueryFilters()
            .AnyAsync(
                team => team.Name == name && (excludedId == null || team.Id != excludedId),
                cancellationToken
            );
        if (conflict)
            throw TeamExceptions.NameConflict();
    }

    private async Task SaveWithNameConflictHandlingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == TeamConstraintNames.NameUniqueIndex)
        {
            throw TeamExceptions.NameConflict();
        }
    }

    private static TeamResponse ToResponse(Team team) =>
        new(team.Id, team.Name, team.IsActive, team.CreatedAt, team.UpdatedAt);
}
