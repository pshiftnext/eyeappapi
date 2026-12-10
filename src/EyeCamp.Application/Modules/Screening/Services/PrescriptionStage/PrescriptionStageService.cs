using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.ExaminationStage;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.PrescriptionStage;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Screening.Validation;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.PrescriptionStage;

public sealed class PrescriptionStageService(
    IEyeCampDbContext db,
    ICurrentUser user,
    ICampLookup camps,
    ITeamScope scope,
    PrescriptionStageDataValidator validator,
    PrescriptionStageSubmitValidator submitValidator
)
{
    public async Task<PrescriptionStageResponse> GetAsync(Guid id, CancellationToken ct)
    {
        var visit = await db.Visits.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.VisitId == id && x.Stage == 4, ct)
            ?? throw ScreeningExceptions.VisitNotFound();
        if (
            !StageVisibility.CanRead(
                stage.Status,
                user.HasPermission(ScreeningPermissions.Stage4Manage)
            )
        )
            throw ScreeningExceptions.VisitNotFound();
        var examination = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.VisitId == id && x.Stage == 3, ct);
        var decision = StageDataSerializer
            .Deserialize<ExaminationStageData>(examination?.Data)
            ?.Diagnosis;
        return new(
            4,
            StageStatusCodes.Map(stage.Status),
            StageDataSerializer.Deserialize<PrescriptionStageData>(stage.Data),
            stage.SchemaVersion,
            stage.Version,
            new(decision?.ReferralRequired, decision?.ReferralUrgency)
        );
    }

    public async Task<PrescriptionStageResponse> SaveAsync(
        Guid id,
        SavePrescriptionStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadOrCreateStageAsync(db, id, 4, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 4);
        VisitStageAccess.EnsureEditable(visit, stage, 4, request.Version);
        await ValidateReferralAsync(id, request.Data, ct);
        await validator.ValidateAndThrowAsync(request.Data, ct);
        var data = request.Data with
        {
            MatchesOptometry = await MatchesOptometryAsync(id, request.Data, ct),
        };
        stage.Save(StageDataSerializer.Serialize(data), user.UserId, DateTime.UtcNow);
        visit.AdvanceVersion();
        await db.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<PrescriptionStageResponse> SubmitAsync(
        Guid id,
        SubmitPrescriptionStageRequest request,
        CancellationToken ct
    )
    {
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 4, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 4);
        VisitStageAccess.EnsureEditable(visit, stage, 4, request.Version);
        var data = StageDataSerializer.Deserialize<PrescriptionStageData>(stage.Data)
            ?? new PrescriptionStageData();
        await ValidateReferralAsync(id, data, ct);
        await validator.ValidateAndThrowAsync(data, ct);
        await submitValidator.ValidateAndThrowAsync(data, ct);
        data = data with { MatchesOptometry = await MatchesOptometryAsync(id, data, ct) };
        stage.Save(StageDataSerializer.Serialize(data), user.UserId, DateTime.UtcNow);
        await StageHandoff.SubmitAsync(
            db,
            new StageHandoffRequest(
                visit,
                stage,
                user.UserId,
                DateTime.UtcNow,
                new(false),
                ct,
                PrescriptionIssued: data.PrescriptionIssued
            )
        );
        await db.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<PrescriptionStageResponse> CopyOptometryAsync(
        Guid id,
        CopyOptometryRequest request,
        CancellationToken ct
    )
    {
        if (!request.Confirmed)
            throw new ValidationException("Confirmed must be true.");
        var (visit, stage) = await VisitStageAccess.LoadAsync(db, id, 4, ct);
        await VisitStageAccess.EnsureCampAvailableAsync(visit, camps, scope, ct);
        StageSequence.EnsureOpen(visit, stage, 4);
        VisitStageAccess.EnsureEditable(visit, stage, 4, request.Version);
        var data = StageDataSerializer.Deserialize<PrescriptionStageData>(stage.Data)
            ?? new PrescriptionStageData();
        if (data.PrescriptionIssued != true)
            throw ScreeningExceptions.OptometryCopyUnavailable();
        var optometryRow = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.VisitId == id && x.Stage == 2, ct);
        var optometry = StageDataSerializer.Deserialize<OptometryStageData>(optometryRow?.Data);
        var refraction = optometry?.SubjectiveRefraction;
        if (refraction?.Right?.Status != "recorded" && refraction?.Left?.Status != "recorded")
            throw ScreeningExceptions.OptometryCopyUnavailable();
        var copied = data with
        {
            FinalRx = new(
                CopyEye(refraction?.Right, data.FinalRx?.Right),
                CopyEye(refraction?.Left, data.FinalRx?.Left)
            ),
            PupillaryDistance = optometry?.PupillaryDistance ?? data.PupillaryDistance,
        };
        copied = copied with { MatchesOptometry = await MatchesOptometryAsync(id, copied, ct) };
        stage.Save(StageDataSerializer.Serialize(copied), user.UserId, DateTime.UtcNow);
        visit.AdvanceVersion();
        await db.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    private static FinalRxEyeData? CopyEye(
        SubjectiveRefractionEyeData? source,
        FinalRxEyeData? target
    ) =>
        source?.Status != "recorded"
            ? target
            : new(
                source.Sphere,
                source.Cylinder,
                source.Axis,
                source.NearAdd,
                source.CorrectedDistanceVa,
                source.CorrectedNearVa,
                target?.PrismDioptres,
                target?.Base
            );

    private async Task ValidateReferralAsync(
        Guid id,
        PrescriptionStageData data,
        CancellationToken ct
    )
    {
        if (data.Referral is null)
            return;
        var examination = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.VisitId == id && x.Stage == 3, ct);
        var required = StageDataSerializer
            .Deserialize<ExaminationStageData>(examination?.Data)
            ?.Diagnosis?.ReferralRequired;
        if (required != true)
            throw ScreeningExceptions.ReferralDetailsNotAllowed();
    }

    private async Task<bool> MatchesOptometryAsync(
        Guid id,
        PrescriptionStageData data,
        CancellationToken ct
    )
    {
        var stage = await db
            .VisitStages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.VisitId == id && x.Stage == 2, ct);
        var source = StageDataSerializer
            .Deserialize<OptometryStageData>(stage?.Data)
            ?.SubjectiveRefraction;
        if (source is null)
            return false;
        var values = new[]
        {
            (source.Right, data.FinalRx?.Right),
            (source.Left, data.FinalRx?.Left),
        }
            .Where(pair => pair.Item1?.Status == "recorded")
            .ToArray();
        return values.Length > 0
            && values.All(pair =>
                pair.Item1!.Sphere == pair.Item2?.Sphere
                && pair.Item1.Cylinder == pair.Item2!.Cylinder
                && pair.Item1.Axis == pair.Item2!.Axis
                && pair.Item1.NearAdd == pair.Item2!.NearAdd
                && pair.Item1.CorrectedDistanceVa == pair.Item2!.DistanceVa
                && pair.Item1.CorrectedNearVa == pair.Item2!.NearVa
            );
    }
}
