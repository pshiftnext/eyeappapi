using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Domain.Modules.Screening;

namespace EyeCamp.Application.Modules.Screening.Services;

internal static class StageVisibility
{
    internal static bool CanRead(ScreeningStageStatus status, bool canManage) =>
        StageStatusCodes.Map(status) != StageStatusCodes.Draft || canManage;
}
