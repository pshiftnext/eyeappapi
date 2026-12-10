using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Services.Camp;
using EyeCamp.Application.Modules.Screening.Services.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.Services.Registration;
using EyeCamp.Application.Modules.Screening.Services.Visits;
using EyeCamp.Application.Modules.Students.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Screening.Controllers;

[ApiController]
[Route("api/screening")]
public sealed class ScreeningController : ControllerBase
{
    [HttpGet("camps"), HasPermission(ScreeningPermissions.Stage1View)]
    public async Task<ActionResult<IReadOnlyCollection<AssignedCampResponse>>> Camps(
        [FromServices] AssignedCampService service,
        CancellationToken ct
    ) => Ok(await service.ListAsync(ct));

    [HttpGet("clinical-value-sets"), HasPermission(ScreeningPermissions.Stage1View)]
    public async Task<ActionResult<ClinicalValueSetsResponse>> ClinicalValueSets(
        [FromServices] GetClinicalValueSetsService service,
        CancellationToken ct
    ) => Ok(await service.ExecuteAsync(ct));

    [HttpGet("camps/{campId:guid}/students"), HasPermission(ScreeningPermissions.Stage1Manage)]
    public async Task<ActionResult<IReadOnlyCollection<StudentIdentity>>> Students(
        Guid campId,
        [FromQuery] string? search,
        [FromServices] CampStudentService service,
        CancellationToken ct
    ) => Ok(await service.SearchAsync(campId, search, ct));

    [HttpPost("camps/{campId:guid}/students"), HasPermission(ScreeningPermissions.Stage1Manage)]
    public async Task<ActionResult<StudentRegistrationResult>> Register(
        Guid campId,
        RegisterStudentRequest request,
        [FromServices] CampStudentService service,
        CancellationToken ct
    )
    {
        var result = await service.RegisterAsync(campId, request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("visits"), HasPermission(ScreeningPermissions.Stage1Manage)]
    public async Task<ActionResult<VisitResponse>> Start(
        StartVisitRequest request,
        [FromServices] StartVisitService service,
        CancellationToken ct
    )
    {
        var result = await service.ExecuteAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [
        HttpGet("camps/{campId:guid}/registration-queue"),
        HasPermission(ScreeningPermissions.Stage1Manage)
    ]
    public async Task<ActionResult<IReadOnlyCollection<QueueItemResponse>>> Queue(
        Guid campId,
        [FromServices] VisitService service,
        CancellationToken ct
    ) => Ok(await service.GetQueueAsync(campId, ct));

    [HttpGet("visits/{id:guid}"), HasPermission(ScreeningPermissions.Stage1View)]
    public async Task<ActionResult<VisitDetailResponse>> Visit(
        Guid id,
        [FromServices] VisitService service,
        CancellationToken ct
    ) => Ok(await service.GetVisitAsync(id, ct));

    [HttpPut("visits/{id:guid}/registration"), HasPermission(ScreeningPermissions.Stage1Manage)]
    public async Task<ActionResult<VisitStageResponse>> Save(
        Guid id,
        SaveRegistrationRequest request,
        [FromServices] RegistrationStageService service,
        CancellationToken ct
    ) => Ok(await service.SaveAsync(id, request, ct));

    [
        HttpPost("visits/{id:guid}/registration/submit"),
        HasPermission(ScreeningPermissions.Stage1Manage)
    ]
    public async Task<ActionResult<VisitStageResponse>> Submit(
        Guid id,
        SubmitRegistrationRequest request,
        [FromServices] RegistrationStageService service,
        CancellationToken ct
    ) => Ok(await service.SubmitAsync(id, request, ct));
}
