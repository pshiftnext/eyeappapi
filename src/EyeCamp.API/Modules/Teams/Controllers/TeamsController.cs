using EyeCamp.API.Security;
using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Teams.DTOs;
using EyeCamp.Application.Modules.Teams.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Teams.Controllers;

[ApiController]
[Route("api/v1/teams")]
public sealed class TeamsController(TeamService teamService) : ControllerBase
{
    [HttpPost]
    [HasPermission(TeamPermissions.Create)]
    [ProducesResponseType<TeamResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TeamResponse>> Create(
        CreateTeamRequest request,
        CancellationToken cancellationToken
    )
    {
        var team = await teamService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = team.Id }, team);
    }

    [HttpGet]
    [HasPermission(TeamPermissions.View)]
    [ProducesResponseType<PagedResult<TeamResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TeamResponse>>> GetPage(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken = default
    ) => Ok(await teamService.GetPageAsync(request.Page, request.PageSize, cancellationToken));

    [HttpGet("{id:guid}")]
    [HasPermission(TeamPermissions.View)]
    [ProducesResponseType<TeamResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TeamResponse>> Get(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await teamService.GetAsync(id, cancellationToken));

    [HttpPut("{id:guid}")]
    [HasPermission(TeamPermissions.Edit)]
    [ProducesResponseType<TeamResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TeamResponse>> Update(
        Guid id,
        UpdateTeamRequest request,
        CancellationToken cancellationToken
    ) => Ok(await teamService.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    [HasPermission(TeamPermissions.Deactivate)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await teamService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
