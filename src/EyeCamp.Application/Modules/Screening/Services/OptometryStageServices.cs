using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Screening.Validation;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.OptometryServices;

public sealed class OptometryStageService(
    IEyeCampDbContext db,
    ICampLookup camps,
    ITeamScope scope,
    ICurrentUser user,
    OptometryStageDataValidator validator,
    OptometryStageSubmitValidator submitValidator
)
{
    public async Task<OptometryStageResponse> SaveAsync(
        Guid id,
        SaveOptometryStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadOrCreateStageAsync(db, id, 2, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        VisitStageAccess.EnsureEditable(visit, stage, 2, request.Version);
        await validator.ValidateAndThrowAsync(request.Data, ct);
        stage.Save(StageDataSerializer.Serialize(request.Data), user.UserId, DateTime.UtcNow);
        visit.AdvanceVersion();
        await db.SaveChangesAsync(ct);
        return new(
            2,
            StageStatusCodes.Map(stage.Status),
            request.Data,
            stage.SchemaVersion,
            stage.Version
        );
    }

    public async Task<OptometryStageResponse> SubmitAsync(
        Guid id,
        SubmitOptometryStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 2, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        VisitStageAccess.EnsureEditable(visit, stage, 2, request.Version);
        var data = StageDataSerializer.Deserialize<OptometryStageData>(stage.Data)
            ?? new OptometryStageData();
        await validator.ValidateAndThrowAsync(data, ct);
        await submitValidator.ValidateAndThrowAsync(data, ct);
        var now = DateTime.UtcNow;
        stage.Submit(user.UserId, now);
        visit.AdvanceStage();
        db.VisitStages.Add(
            new VisitStage(Guid.CreateVersion7(), visit.Id, visit.CampId, visit.TeamId, 3, now)
        );
        db.VisitEvents.Add(
            new VisitEvent(
                Guid.CreateVersion7(),
                visit.Id,
                visit.CampId,
                visit.TeamId,
                VisitEventType.StageSubmitted,
                2,
                user.UserId,
                now
            )
        );
        await db.SaveChangesAsync(ct);
        return new(2, StageStatusCodes.Map(stage.Status), data, stage.SchemaVersion, stage.Version);
    }
}
