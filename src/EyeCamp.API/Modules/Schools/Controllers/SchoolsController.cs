using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Schools.DTOs;
using EyeCamp.Application.Modules.Schools.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Schools.Controllers;

[ApiController]
[Route("api/schools")]
public sealed class SchoolsController(SchoolService schoolService) : ControllerBase
{
    [HttpPost]
    [HasPermission(SchoolPermissions.Create)]
    [ProducesResponseType<SchoolResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SchoolResponse>> Create(
        CreateSchoolRequest request,
        CancellationToken cancellationToken
    )
    {
        var school = await schoolService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = school.Id }, school);
    }

    [HttpGet]
    [HasPermission(SchoolPermissions.View)]
    [ProducesResponseType<PagedResult<SchoolSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SchoolSummaryResponse>>> List(
        [FromQuery] PaginationRequest pagination,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        CancellationToken cancellationToken
    ) =>
        Ok(
            await schoolService.ListAsync(
                pagination.Page,
                pagination.PageSize,
                isActive,
                search,
                cancellationToken
            )
        );

    [HttpGet("{id:guid}")]
    [HasPermission(SchoolPermissions.View)]
    [ProducesResponseType<SchoolResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SchoolResponse>> Get(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await schoolService.GetAsync(id, cancellationToken));

    [HttpPut("{id:guid}")]
    [HasPermission(SchoolPermissions.Edit)]
    [ProducesResponseType<SchoolResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SchoolResponse>> Update(
        Guid id,
        UpdateSchoolRequest request,
        CancellationToken cancellationToken
    ) => Ok(await schoolService.UpdateAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/archive")]
    [HasPermission(SchoolPermissions.Archive)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        await schoolService.ArchiveAsync(id, cancellationToken);
        return NoContent();
    }
}
