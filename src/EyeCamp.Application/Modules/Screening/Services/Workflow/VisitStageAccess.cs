using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.Workflow;

internal static class VisitStageAccess
{
    internal static async Task<(Visit Visit, VisitStage Stage)> LoadOrCreateStageAsync(
        IEyeCampDbContext db,
        Guid id,
        int stageNumber,
        CancellationToken ct
    )
    {
        var visit = await db.Visits.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var stage = await db.VisitStages.FirstOrDefaultAsync(
            x => x.VisitId == id && x.Stage == stageNumber,
            ct
        );
        if (stage is null)
        {
            stage = new VisitStage(
                Guid.CreateVersion7(),
                visit.Id,
                visit.CampId,
                visit.TeamId,
                stageNumber,
                DateTime.UtcNow
            );
            db.VisitStages.Add(stage);
        }
        return (visit, stage);
    }

    internal static async Task<(Visit Visit, VisitStage Stage)> LoadAsync(
        IEyeCampDbContext db,
        Guid id,
        int stageNumber,
        CancellationToken ct
    )
    {
        var visit = await db.Visits.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var stage = await db.VisitStages.FirstOrDefaultAsync(
            x => x.VisitId == id && x.Stage == stageNumber,
            ct
        ) ?? throw ScreeningExceptions.VisitNotFound();
        return (visit, stage);
    }

    internal static async Task EnsureCampAvailableAsync(
        Visit visit,
        ICampLookup camps,
        ITeamScope scope,
        CancellationToken ct
    )
    {
        var context = await camps.GetAssignedCampAsync(visit.CampId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress || context.TeamId != visit.TeamId)
            throw ScreeningExceptions.CampNotAvailable();
    }

    internal static void EnsureEditable(
        Visit visit,
        VisitStage stage,
        int stageNumber,
        long requestVersion
    )
    {
        if (visit.CurrentStage != stageNumber)
            throw ScreeningExceptions.StageNotCurrent();
        if (stage.Status == ScreeningStageStatus.Submitted)
            throw ScreeningExceptions.StageSubmitted();
        if (stage.Version != requestVersion)
            throw ScreeningExceptions.VersionConflict();
    }
}
