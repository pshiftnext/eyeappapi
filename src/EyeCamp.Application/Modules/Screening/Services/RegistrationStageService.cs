using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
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
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 1, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        VisitStageAccess.EnsureEditable(visit, stage, 1, request.Version);
        stage.Save(StageDataSerializer.Serialize(request.Data), user.UserId, DateTime.UtcNow);
        await db.SaveChangesAsync(ct);
        return new(
            1,
            StageStatusCodes.Map(stage.Status),
            request.Data,
            stage.SchemaVersion,
            stage.Version
        );
    }

    public async Task<VisitStageResponse> SubmitAsync(
        Guid id,
        SubmitRegistrationRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 1, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        VisitStageAccess.EnsureEditable(visit, stage, 1, request.Version);
        await ValidateForSubmitAsync(stage.Data, ct);
        var now = DateTime.UtcNow;
        stage.Submit(user.UserId, now);
        visit.AdvanceStage();
        if (!await db.VisitStages.AnyAsync(item => item.VisitId == visit.Id && item.Stage == 2, ct))
            db.VisitStages.Add(
                new VisitStage(Guid.CreateVersion7(), visit.Id, visit.CampId, visit.TeamId, 2, now)
            );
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
            StageStatusCodes.Map(stage.Status),
            StageDataSerializer.Deserialize(stage.Data),
            stage.SchemaVersion,
            stage.Version
        );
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
}
