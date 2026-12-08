using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps;

public sealed class CampLookup(IEyeCampDbContext dbContext) : ICampLookup
{
    public async Task<CampWorkContext?> GetWorkContextAsync(
        Guid campId,
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    )
    {
        var row = await dbContext
            .CampTeams.AsNoTracking()
            .Where(assignment =>
                assignment.CampId == campId
                && assignment.UnassignedAt == null
                && userTeamIds.Contains(assignment.TeamId)
            )
            .Join(
                dbContext.Camps.AsNoTracking(),
                assignment => assignment.CampId,
                camp => camp.Id,
                (assignment, camp) => new { assignment, camp }
            )
            .Select(item => new CampWorkContext(
                item.camp.Id,
                item.camp.Name,
                item.camp.SchoolId,
                item.assignment.TeamId,
                item.assignment.TokenLabel,
                item.camp.Status == CampStatus.InProgress
            ))
            .FirstOrDefaultAsync(cancellationToken);
        return row;
    }

    public async Task<IReadOnlyCollection<CampWorkContext>> ListInProgressWorkContextsAsync(
        IReadOnlyCollection<Guid> userTeamIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .CampTeams.AsNoTracking()
            .Where(assignment =>
                assignment.UnassignedAt == null && userTeamIds.Contains(assignment.TeamId)
            )
            .Join(
                dbContext.Camps.AsNoTracking().Where(camp => camp.Status == CampStatus.InProgress),
                assignment => assignment.CampId,
                camp => camp.Id,
                (assignment, camp) => new { assignment, camp }
            )
            .Select(item => new CampWorkContext(
                item.camp.Id,
                item.camp.Name,
                item.camp.SchoolId,
                item.assignment.TeamId,
                item.assignment.TokenLabel,
                true
            ))
            .ToArrayAsync(cancellationToken);
}
