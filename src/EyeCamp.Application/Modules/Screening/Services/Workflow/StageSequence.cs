using EyeCamp.Application.Modules.Screening.ExaminationStage;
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
    CancellationToken CancellationToken,
    bool? ReferralRequired = null,
    string? ReferralUrgency = null,
    bool? PrescriptionIssued = null
);

internal static class StageHandoff
{
    internal static async Task SubmitAsync(IEyeCampDbContext db, StageHandoffRequest request)
    {
        request.Stage.Submit(request.UserId, request.Now);
        if (StageSequence.IsLastStage(request.Stage.Stage))
        {
            await CompleteVisitAsync(db, request);
            return;
        }
        await CreateNextStageAsync(db, request);
        request.Visit.AdvanceStage();
        db.VisitEvents.Add(CreateSubmittedEvent(request));
    }

    private static async Task CompleteVisitAsync(IEyeCampDbContext db, StageHandoffRequest request)
    {
        var examination = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.VisitId == request.Visit.Id && item.Stage == 3,
                request.CancellationToken
            );
        var examinationData = Utils.StageDataSerializer.Deserialize<ExaminationStageData>(
            examination?.Data
        );
        var diagnosis = examinationData?.Diagnosis;
        request.Visit.Complete(
            request.Now,
            diagnosis?.ReferralRequired,
            diagnosis?.ReferralUrgency,
            request.PrescriptionIssued
        );
        db.VisitEvents.Add(CreateSubmittedEvent(request));
        db.VisitEvents.Add(
            new VisitEvent(
                Guid.CreateVersion7(),
                request.Visit.Id,
                request.Visit.CampId,
                request.Visit.TeamId,
                VisitEventType.VisitCompleted,
                null,
                request.UserId,
                request.Now
            )
        );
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
