using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.Workflow;

internal static class StageSequence
{
    internal const int FirstStage = 1;
    internal const int LastStage = 4;

    internal static int NextStage(int stage) => stage + 1;

    internal static bool IsLastStage(int stage) => stage == LastStage;

    internal static void EnsureOpen(Visit visit, VisitStage stageRow, int stage)
    {
        if (visit.Status != VisitStatus.InProgress)
            throw ScreeningExceptions.StageNotCurrent();
        if (visit.CurrentStage != stage)
            throw ScreeningExceptions.StageNotCurrent();
        if (stageRow.Status == ScreeningStageStatus.Submitted)
            throw ScreeningExceptions.StageSubmitted();
    }
}

internal sealed record StageHandoffOptions(bool EnsureNextStageMissing);

internal sealed record StageHandoffRequest(
    Visit Visit,
    VisitStage Stage,
    Guid UserId,
    DateTime Now,
    StageHandoffOptions Options,
    CancellationToken CancellationToken
);

internal static class StageHandoff
{
    internal static async Task SubmitAsync(IEyeCampDbContext db, StageHandoffRequest request)
    {
        request.Stage.Submit(request.UserId, request.Now);
        await CreateNextStageAsync(db, request);
        request.Visit.AdvanceStage();
        db.VisitEvents.Add(CreateSubmittedEvent(request));
    }

    private static async Task CreateNextStageAsync(
        IEyeCampDbContext db,
        StageHandoffRequest request
    )
    {
        var nextStage = StageSequence.NextStage(request.Stage.Stage);
        if (
            request.Options.EnsureNextStageMissing
            && await db.VisitStages.AnyAsync(
                item => item.VisitId == request.Visit.Id && item.Stage == nextStage,
                request.CancellationToken
            )
        )
            return;
        db.VisitStages.Add(
            new VisitStage(
                Guid.CreateVersion7(),
                request.Visit.Id,
                request.Visit.CampId,
                request.Visit.TeamId,
                nextStage,
                request.Now
            )
        );
    }

    private static VisitEvent CreateSubmittedEvent(StageHandoffRequest request) =>
        new(
            Guid.CreateVersion7(),
            request.Visit.Id,
            request.Visit.CampId,
            request.Visit.TeamId,
            VisitEventType.StageSubmitted,
            request.Stage.Stage,
            request.UserId,
            request.Now
        );
}
