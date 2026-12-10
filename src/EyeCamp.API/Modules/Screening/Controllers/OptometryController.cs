using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Services.OptometryStage;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Screening.Controllers;

[ApiController]
[Route("api/screening")]
public sealed class OptometryController : ControllerBase
{
    [HttpGet("visits/{id:guid}/optometry"), HasPermission(ScreeningPermissions.Stage2View)]
    public async Task<ActionResult<OptometryStageResponse>> Get(
        Guid id,
        [FromServices] OptometryStageService service,
        CancellationToken ct
    ) => Ok(await service.GetAsync(id, ct));

    [HttpGet("camps/{campId:guid}/vision-queue"), HasPermission(ScreeningPermissions.Stage2Manage)]
    public async Task<ActionResult<IReadOnlyCollection<VisionQueueItemResponse>>> Queue(
        Guid campId,
        [FromServices] OptometryQueueService service,
        CancellationToken ct
    ) => Ok(await service.ExecuteAsync(campId, ct));

    [HttpPut("visits/{id:guid}/optometry"), HasPermission(ScreeningPermissions.Stage2Manage)]
    public async Task<ActionResult<OptometryStageResponse>> Save(
        Guid id,
        SaveOptometryStageRequest request,
        [FromServices] OptometryStageService service,
        CancellationToken ct
    ) => Ok(await service.SaveAsync(id, request, ct));

    [
        HttpPost("visits/{id:guid}/optometry/submit"),
        HasPermission(ScreeningPermissions.Stage2Manage)
    ]
    public async Task<ActionResult<OptometryStageResponse>> Submit(
        Guid id,
        SubmitOptometryStageRequest request,
        [FromServices] OptometryStageService service,
        CancellationToken ct
    ) => Ok(await service.SubmitAsync(id, request, ct));
}
