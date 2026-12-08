using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Screening.Validators;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services;

public sealed class RegistrationStageService(
    IEyeCampDbContext db,
    ICampLookup camps,
    ITeamScope scope,
    ICurrentUser user,
    RegistrationStageValidator draftValidator,
    RegistrationStageSubmitValidator submitValidator
)
{
    public async Task<VisitStageResponse> SaveAsync(
        Guid id,
        SaveRegistrationRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await FindAsync(id, ct);
        await EnsureCurrentWorkAsync(visit, ct);
        EnsureEditable(visit.CurrentStage, stage.Status, stage.Version, request.Version);
        stage.Save(StageDataSerializer.Serialize(request.Data), user.UserId, DateTime.UtcNow);
        await db.SaveChangesAsync(ct);
        return new(1, "draft", request.Data, stage.SchemaVersion, stage.Version);
    }

    public async Task<VisitStageResponse> SubmitAsync(
        Guid id,
        SubmitRegistrationRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await FindAsync(id, ct);
        await EnsureCurrentWorkAsync(visit, ct);
        EnsureEditable(visit.CurrentStage, stage.Status, stage.Version, request.Version);
        await ValidateForSubmitAsync(stage.Data, ct);
        var now = DateTime.UtcNow;
        stage.Submit(user.UserId, now);
        visit.AdvanceStage();
        db.VisitEvents.Add(
            new VisitEvent(
                Guid.CreateVersion7(),
                visit.Id,
                visit.CampId,
                visit.TeamId,
                VisitEventType.StageSubmitted,
                1,
                user.UserId,
                now
            )
        );
        await db.SaveChangesAsync(ct);
        return new(
            1,
            "submitted",
            StageDataSerializer.Deserialize(stage.Data),
            stage.SchemaVersion,
            stage.Version
        );
    }

    private async Task<(Visit Visit, VisitStage Stage)> FindAsync(Guid id, CancellationToken ct)
    {
        var visit = await db.Visits.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var stage = await db.VisitStages.FirstOrDefaultAsync(
            item => item.VisitId == id && item.Stage == 1,
            ct
        ) ?? throw ScreeningExceptions.VisitNotFound();
        return (visit, stage);
    }

    private async Task EnsureCurrentWorkAsync(Visit visit, CancellationToken ct)
    {
        var context = await camps.GetAssignedCampAsync(visit.CampId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress || context.TeamId != visit.TeamId)
            throw ScreeningExceptions.CampNotAvailable();
    }

    private async Task ValidateForSubmitAsync(string? data, CancellationToken ct)
    {
        var registration = StageDataSerializer.Deserialize(data);
        var draft = await draftValidator.ValidateAsync(registration, ct);
        var submit = await submitValidator.ValidateAsync(registration, ct);
        var errors = draft.Errors.Concat(submit.Errors).ToArray();
        if (errors.Length > 0)
            throw new ValidationException(errors);
    }

    private static void EnsureEditable(
        int currentStage,
        ScreeningStageStatus status,
        long currentVersion,
        long requestVersion
    )
    {
        if (currentStage != 1)
            throw ScreeningExceptions.StageNotCurrent();
        if (status == ScreeningStageStatus.Submitted)
            throw ScreeningExceptions.StageSubmitted();
        if (currentVersion != requestVersion)
            throw ScreeningExceptions.VersionConflict();
    }
}
