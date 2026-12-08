using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services;

public sealed class VisitService(
    IEyeCampDbContext db,
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope
)
{
    public async Task<IReadOnlyCollection<QueueItemResponse>> GetQueueAsync(
        Guid campId,
        CancellationToken ct
    )
    {
        var context = await camps.GetAssignedCampAsync(campId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress)
            throw ScreeningExceptions.CampNotAvailable();
        var visits = await db
            .Visits.AsNoTracking()
            .Where(item => item.CampId == campId && item.CurrentStage == 1)
            .OrderBy(item => item.TokenNumber)
            .ToArrayAsync(ct);
        var names = await students.GetManyAsync(
            visits.Select(item => item.StudentId).ToArray(),
            ct
        );
        var namesById = names.ToDictionary(item => item.Id);
        var states = await db
            .VisitStages.AsNoTracking()
            .Where(item =>
                visits.Select(visit => visit.Id).Contains(item.VisitId) && item.Stage == 1
            )
            .ToDictionaryAsync(item => item.VisitId, ct);
        return visits
            .Where(item => namesById.ContainsKey(item.StudentId) && states.ContainsKey(item.Id))
            .Select(item => new QueueItemResponse(
                item.Id,
                item.StudentId,
                namesById[item.StudentId].FullName,
                item.TokenLabel,
                item.TokenNumber,
                TokenFormatter.Format(item.TokenLabel, item.TokenNumber),
                item.AgeAtVisit,
                item.ClassAtVisit,
                item.SectionAtVisit,
                states[item.Id].Data is null ? "waiting" : "in_progress"
            ))
            .ToArray();
    }

    public async Task<VisitDetailResponse> GetVisitAsync(Guid id, CancellationToken ct)
    {
        var visit = await db.Visits.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var student = await students.GetAsync(visit.StudentId, ct)
            ?? throw ScreeningExceptions.StudentNotFound();
        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(item => item.VisitId == id && item.Stage == 1, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var events = await db
            .VisitEvents.AsNoTracking()
            .Where(item => item.VisitId == id)
            .OrderBy(item => item.OccurredAt)
            .Select(item => new VisitEventResponse(
                item.Type == Domain.Modules.Screening.VisitEventType.VisitCreated
                    ? "visit_created"
                    : "stage_submitted",
                item.Stage,
                item.ActorUserId,
                item.OccurredAt
            ))
            .ToArrayAsync(ct);
        return new(
            StartVisitService.Map(visit, student.FullName),
            new(
                1,
                stage.Status == Domain.Modules.Screening.ScreeningStageStatus.Draft
                    ? "draft"
                    : "submitted",
                StageDataSerializer.Deserialize(stage.Data),
                stage.SchemaVersion,
                stage.Version
            ),
            events
        );
    }
}
