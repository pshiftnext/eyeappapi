using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.ExaminationStage;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Screening.Validation;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.ExaminationStage;

public sealed class ExaminationStageService(
    IEyeCampDbContext db,
    ICurrentUser user,
    ICampLookup camps,
    ITeamScope scope,
    ExaminationStageDataValidator validator,
    ExaminationStageSubmitValidator submitValidator
)
{
    public async Task<ExaminationStageResponse> GetAsync(Guid id, CancellationToken ct)
    {
        if (!await db.Visits.AnyAsync(visit => visit.Id == id, ct))
            throw ScreeningExceptions.VisitNotFound();
        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(item => item.VisitId == id && item.Stage == 3, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        if (
            !StageVisibility.CanRead(
                stage.Status,
                user.HasPermission(ScreeningPermissions.Stage3Manage)
            )
        )
            throw ScreeningExceptions.VisitNotFound();
        return Response(stage, StageDataSerializer.Deserialize<ExaminationStageData>(stage.Data));
    }

    private static ExaminationStageResponse Response(
        VisitStage stage,
        ExaminationStageData? data
    ) => new(3, StageStatusCodes.Map(stage.Status), data, stage.SchemaVersion, stage.Version);

    public async Task<ExaminationStageResponse> SaveAsync(
        Guid id,
        SaveExaminationStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadOrCreateStageAsync(db, id, 3, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 3);
        VisitStageAccess.EnsureEditable(visit, stage, 3, request.Version);
        await validator.ValidateAndThrowAsync(request.Data, ct);
        stage.Save(StageDataSerializer.Serialize(request.Data), user.UserId, DateTime.UtcNow);
        visit.AdvanceVersion();
        await db.SaveChangesAsync(ct);
        return Response(stage, request.Data);
    }

    public async Task<ExaminationStageResponse> SubmitAsync(
        Guid id,
        SubmitExaminationStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 3, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 3);
        VisitStageAccess.EnsureEditable(visit, stage, 3, request.Version);
        var data = StageDataSerializer.Deserialize<ExaminationStageData>(stage.Data)
            ?? new ExaminationStageData();
        await validator.ValidateAndThrowAsync(data, ct);
        await submitValidator.ValidateAndThrowAsync(data, ct);
        await StageHandoff.SubmitAsync(
            db,
            new StageHandoffRequest(visit, stage, user.UserId, DateTime.UtcNow, new(false), ct)
        );
        await db.SaveChangesAsync(ct);
        return Response(stage, data);
    }
}
