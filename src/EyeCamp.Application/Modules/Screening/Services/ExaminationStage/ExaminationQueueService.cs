using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.ExaminationStage;

public sealed class ExaminationQueueService(
    IEyeCampDbContext db,
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope
)
{
    public async Task<IReadOnlyCollection<DoctorQueueItemResponse>> ExecuteAsync(
        Guid campId,
        CancellationToken ct
    )
    {
        var context = await camps.GetAssignedCampAsync(campId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress)
            throw ScreeningExceptions.CampNotAvailable();
        var visits = await db
            .Visits.AsNoTracking()
            .Where(visit => visit.CampId == campId && visit.CurrentStage == 3)
            .OrderBy(visit => visit.TokenNumber)
            .ToArrayAsync(ct);
        var names = (
            await students.GetManyAsync(visits.Select(visit => visit.StudentId).ToArray(), ct)
        ).ToDictionary(student => student.Id);
        var stages = await db
            .VisitStages.AsNoTracking()
            .Where(stage =>
                visits.Select(visit => visit.Id).Contains(stage.VisitId) && stage.Stage == 3
            )
            .ToDictionaryAsync(stage => stage.VisitId, ct);
        return visits
            .Where(visit => names.ContainsKey(visit.StudentId) && stages.ContainsKey(visit.Id))
            .Select(visit => new DoctorQueueItemResponse(
                visit.Id,
                visit.StudentId,
                names[visit.StudentId].FullName,
                visit.TokenLabel,
                visit.TokenNumber,
                TokenFormatter.Format(visit.TokenLabel, visit.TokenNumber),
                visit.AgeAtVisit,
                visit.ClassAtVisit,
                visit.SectionAtVisit,
                QueueStateCodes.FromData(stages[visit.Id].Data)
            ))
            .ToArray();
    }
}
