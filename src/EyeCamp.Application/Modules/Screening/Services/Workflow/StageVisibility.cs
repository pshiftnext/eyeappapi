using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.Services.Workflow;
using EyeCamp.Domain.Modules.Screening;

namespace EyeCamp.Application.Modules.Screening.Services.Workflow;

internal static class StageVisibility
{
    internal static bool CanRead(ScreeningStageStatus status, bool canManage) =>
        StageStatusCodes.Map(status) != StageStatusCodes.Draft || canManage;
}
