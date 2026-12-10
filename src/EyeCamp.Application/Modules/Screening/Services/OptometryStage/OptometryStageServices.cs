using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Screening.Validation;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.OptometryStage;

public sealed class OptometryStageService(
    IEyeCampDbContext db,
    ICampLookup camps,
    ITeamScope scope,
    ICurrentUser user,
    OptometryStageDataValidator validator,
    OptometryStageSubmitValidator submitValidator
)
{
    public async Task<OptometryStageResponse> GetAsync(Guid id, CancellationToken ct)
    {
        var visitExists = await db.Visits.AnyAsync(item => item.Id == id, ct);
        if (!visitExists)
            throw ScreeningExceptions.VisitNotFound();

        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(item => item.VisitId == id && item.Stage == 2, ct)
            ?? throw ScreeningExceptions.VisitNotFound();

        if (
            !StageVisibility.CanRead(
                stage.Status,
                user.HasPermission(ScreeningPermissions.Stage2Manage)
            )
        )
            throw ScreeningExceptions.VisitNotFound();

        return new(
            2,
            StageStatusCodes.Map(stage.Status),
            StageDataSerializer.Deserialize<OptometryStageData>(stage.Data),
            stage.SchemaVersion,
            stage.Version
        );
    }

    public async Task<OptometryStageResponse> SaveAsync(
        Guid id,
        SaveOptometryStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadOrCreateStageAsync(db, id, 2, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 2);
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
        StageSequence.EnsureOpen(visit, stage, 2);
        VisitStageAccess.EnsureEditable(visit, stage, 2, request.Version);
        var data = StageDataSerializer.Deserialize<OptometryStageData>(stage.Data)
            ?? new OptometryStageData();
        await validator.ValidateAndThrowAsync(data, ct);
        await submitValidator.ValidateAndThrowAsync(data, ct);
        var now = DateTime.UtcNow;
        await StageHandoff.SubmitAsync(
            db,
            new StageHandoffRequest(visit, stage, user.UserId, now, new(false), ct)
        );
        await db.SaveChangesAsync(ct);
        return new(2, StageStatusCodes.Map(stage.Status), data, stage.SchemaVersion, stage.Version);
    }
}
