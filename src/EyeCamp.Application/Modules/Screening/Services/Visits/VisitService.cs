using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.Visits;

public sealed class VisitService(
    IEyeCampDbContext db,
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope,
    ICurrentUser user
)
{
    public async Task<IReadOnlyCollection<QueueItemResponse>> GetQueueAsync(
        Guid campId,
        CancellationToken ct
    )
    {
        await EnsureCampAvailableAsync(campId, ct);
        var visits = await LoadQueueVisitsAsync(campId, ct);
        var namesById = (
            await students.GetManyAsync(visits.Select(item => item.StudentId).ToArray(), ct)
        ).ToDictionary(item => item.Id);
        var states = await LoadQueueStagesAsync(visits, ct);
        return MapQueue(visits, namesById, states);
    }

    private async Task EnsureCampAvailableAsync(Guid campId, CancellationToken ct)
    {
        var context = await camps.GetAssignedCampAsync(campId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress)
            throw ScreeningExceptions.CampNotAvailable();
    }

    private async Task<Visit[]> LoadQueueVisitsAsync(Guid campId, CancellationToken ct) =>
        await db
            .Visits.AsNoTracking()
            .Where(item => item.CampId == campId && item.CurrentStage == 1)
            .OrderBy(item => item.TokenNumber)
            .ToArrayAsync(ct);

    private async Task<Dictionary<Guid, VisitStage>> LoadQueueStagesAsync(
        IReadOnlyCollection<Visit> visits,
        CancellationToken ct
    ) =>
        await db
            .VisitStages.AsNoTracking()
            .Where(item =>
                visits.Select(visit => visit.Id).Contains(item.VisitId) && item.Stage == 1
            )
            .ToDictionaryAsync(item => item.VisitId, ct);

    private static IReadOnlyCollection<QueueItemResponse> MapQueue(
        IReadOnlyCollection<Visit> visits,
        IReadOnlyDictionary<Guid, StudentIdentity> namesById,
        IReadOnlyDictionary<Guid, VisitStage> states
    ) =>
        visits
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
                QueueStateCodes.FromData(states[item.Id].Data)
            ))
            .ToArray();

    public async Task<VisitDetailResponse> GetVisitAsync(Guid id, CancellationToken ct)
    {
        var (visit, student, stage) = await LoadVisitDetailsAsync(id, ct);
        EnsureStageVisible(stage.Status);
        var events = await LoadEventsAsync(id, ct);
        return MapVisitDetails(visit, student.FullName, stage, events);
    }

    private async Task<(
        Visit Visit,
        StudentIdentity Student,
        VisitStage Stage
    )> LoadVisitDetailsAsync(Guid id, CancellationToken ct)
    {
        var visit = await db.Visits.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var student = await students.GetAsync(visit.StudentId, ct)
            ?? throw ScreeningExceptions.StudentNotFound();
        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(item => item.VisitId == id && item.Stage == 1, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        return (visit, student, stage);
    }

    private void EnsureStageVisible(ScreeningStageStatus status)
    {
        if (!StageVisibility.CanRead(status, user.HasPermission(ScreeningPermissions.Stage1Manage)))
            throw ScreeningExceptions.VisitNotFound();
    }

    private async Task<VisitEventResponse[]> LoadEventsAsync(Guid id, CancellationToken ct) =>
        (
            await db
                .VisitEvents.AsNoTracking()
                .Where(item => item.VisitId == id)
                .OrderBy(item => item.OccurredAt)
                .ToArrayAsync(ct)
        )
            .Select(item => new VisitEventResponse(
                VisitEventTypeCodes.Map(item.Type),
                item.Stage,
                item.ActorUserId,
                item.OccurredAt
            ))
            .ToArray();

    private static VisitDetailResponse MapVisitDetails(
        Visit visit,
        string studentName,
        VisitStage stage,
        IReadOnlyCollection<VisitEventResponse> events
    ) =>
        new(
            StartVisitService.Map(visit, studentName),
            new(
                1,
                StageStatusCodes.Map(stage.Status),
                StageDataSerializer.Deserialize(stage.Data),
                stage.SchemaVersion,
                stage.Version
            ),
            events
        );
}
