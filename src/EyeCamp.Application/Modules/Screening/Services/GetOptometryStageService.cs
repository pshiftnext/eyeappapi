using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.OptometryServices;

public sealed class GetOptometryStageService(IEyeCampDbContext db, ICurrentUser user)
{
    public async Task<OptometryStageResponse> ExecuteAsync(Guid id, CancellationToken ct)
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
}
