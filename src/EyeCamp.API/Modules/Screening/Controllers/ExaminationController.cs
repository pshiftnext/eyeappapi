using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Services.ExaminationStage;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Screening.Controllers;

[ApiController]
[Route("api/screening")]
public sealed class ExaminationController : ControllerBase
{
    [HttpGet("camps/{campId:guid}/doctor-queue"), HasPermission(ScreeningPermissions.Stage3Manage)]
    public async Task<ActionResult<IReadOnlyCollection<DoctorQueueItemResponse>>> Queue(
        Guid campId,
        [FromServices] ExaminationQueueService service,
        CancellationToken ct
    ) => Ok(await service.ExecuteAsync(campId, ct));

    [HttpGet("visits/{id:guid}/examination"), HasPermission(ScreeningPermissions.Stage3View)]
    public async Task<ActionResult<ExaminationStageResponse>> Get(
        Guid id,
        [FromServices] ExaminationStageService service,
        CancellationToken ct
    ) => Ok(await service.GetAsync(id, ct));

    [HttpPut("visits/{id:guid}/examination"), HasPermission(ScreeningPermissions.Stage3Manage)]
    public async Task<ActionResult<ExaminationStageResponse>> Save(
        Guid id,
        SaveExaminationStageRequest request,
        [FromServices] ExaminationStageService service,
        CancellationToken ct
    ) => Ok(await service.SaveAsync(id, request, ct));

    [
        HttpPost("visits/{id:guid}/examination/submit"),
        HasPermission(ScreeningPermissions.Stage3Manage)
    ]
    public async Task<ActionResult<ExaminationStageResponse>> Submit(
        Guid id,
        SubmitExaminationStageRequest request,
        [FromServices] ExaminationStageService service,
        CancellationToken ct
    ) => Ok(await service.SubmitAsync(id, request, ct));
}
