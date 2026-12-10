using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.OptometryStage;

public sealed class OptometryQueueService(
    IEyeCampDbContext db,
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope
)
{
    public async Task<IReadOnlyCollection<VisionQueueItemResponse>> ExecuteAsync(
        Guid campId,
        CancellationToken ct
    )
    {
        var context = await camps.GetAssignedCampAsync(campId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress)
            throw ScreeningExceptions.CampNotAvailable();
        var visits = await db
            .Visits.AsNoTracking()
            .Where(x => x.CampId == campId && x.CurrentStage == 2)
            .OrderBy(x => x.TokenNumber)
            .ToArrayAsync(ct);
        var names = (
            await students.GetManyAsync(visits.Select(x => x.StudentId).ToArray(), ct)
        ).ToDictionary(x => x.Id);
        var stages = await db
            .VisitStages.AsNoTracking()
            .Where(x => visits.Select(v => v.Id).Contains(x.VisitId) && x.Stage == 2)
            .ToDictionaryAsync(x => x.VisitId, ct);
        return visits
            .Where(x => names.ContainsKey(x.StudentId) && stages.ContainsKey(x.Id))
            .Select(x => new VisionQueueItemResponse(
                x.Id,
                x.StudentId,
                names[x.StudentId].FullName,
                x.TokenLabel,
                x.TokenNumber,
                TokenFormatter.Format(x.TokenLabel, x.TokenNumber),
                x.AgeAtVisit,
                x.ClassAtVisit,
                x.SectionAtVisit,
                QueueStateCodes.FromData(stages[x.Id].Data)
            ))
            .ToArray();
    }
}
