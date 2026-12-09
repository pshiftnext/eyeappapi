using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.OptometryStage;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.OptometryServices;

public sealed class GetOptometryStageService(IEyeCampDbContext db)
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

        return new(
            2,
            stage.Status == ScreeningStageStatus.Draft ? "draft" : "submitted",
            StageDataSerializer.Deserialize<OptometryStageData>(stage.Data),
            stage.SchemaVersion,
            stage.Version
        );
    }
}
