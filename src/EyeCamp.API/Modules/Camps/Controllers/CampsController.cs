using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Camps.Contracts;
using EyeCamp.Application.Modules.Camps.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Camps.Controllers;

[ApiController]
[Route("api/camps")]
public sealed class CampsController(CampService campService) : ControllerBase
{
    [HttpGet]
    [HasPermission(CampPermissions.View)]
    [ProducesResponseType<PagedResult<CampSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CampSummaryResponse>>> List(
        [FromQuery] PaginationRequest pagination,
        [FromQuery] Guid? schoolId,
        [FromQuery] string? status,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken
    ) =>
        Ok(
            await campService.ListAsync(
                pagination.Page,
                pagination.PageSize,
                schoolId,
                status,
                from,
                to,
                cancellationToken
            )
        );

    [HttpGet("{id:guid}")]
    [HasPermission(CampPermissions.View)]
    [ProducesResponseType<CampResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CampResponse>> Get(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await campService.GetAsync(id, cancellationToken));

    [HttpPost]
    [HasPermission(CampPermissions.Create)]
    [ProducesResponseType<CampResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampResponse>> Create(
        CreateCampRequest request,
        CancellationToken cancellationToken
    )
    {
        var camp = await campService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = camp.Id }, camp);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(CampPermissions.Edit)]
    [ProducesResponseType<CampResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampResponse>> Update(
        Guid id,
        UpdateCampRequest request,
        CancellationToken cancellationToken
    ) => Ok(await campService.UpdateAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/start")]
    [HasPermission(CampPermissions.Start)]
    [ProducesResponseType<CampResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampResponse>> Start(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await campService.StartAsync(id, cancellationToken));

    [HttpPost("{id:guid}/cancel")]
    [HasPermission(CampPermissions.Cancel)]
    [ProducesResponseType<CampResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampResponse>> Cancel(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await campService.CancelAsync(id, cancellationToken));
}
