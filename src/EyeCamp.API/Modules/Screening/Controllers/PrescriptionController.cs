using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.Contracts;
using EyeCamp.Application.Modules.Screening.Services.PrescriptionStage;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Screening.Controllers;

[ApiController]
[Route("api/screening/visits/{id:guid}/prescription")]
public sealed class PrescriptionController(PrescriptionStageService service) : ControllerBase
{
    [HttpGet, HasPermission(ScreeningPermissions.Stage4View)]
    public async Task<ActionResult<PrescriptionStageResponse>> Get(Guid id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpPut, HasPermission(ScreeningPermissions.Stage4Manage)]
    public async Task<ActionResult<PrescriptionStageResponse>> Save(
        Guid id,
        SavePrescriptionStageRequest request,
        CancellationToken ct
    ) => Ok(await service.SaveAsync(id, request, ct));

    [HttpPost("submit"), HasPermission(ScreeningPermissions.Stage4Manage)]
    public async Task<ActionResult<PrescriptionStageResponse>> Submit(
        Guid id,
        SubmitPrescriptionStageRequest request,
        CancellationToken ct
    ) => Ok(await service.SubmitAsync(id, request, ct));

    [HttpPost("copy-from-optometry"), HasPermission(ScreeningPermissions.Stage4Manage)]
    public async Task<ActionResult<PrescriptionStageResponse>> Copy(
        Guid id,
        CopyOptometryRequest request,
        CancellationToken ct
    ) => Ok(await service.CopyOptometryAsync(id, request, ct));
}
