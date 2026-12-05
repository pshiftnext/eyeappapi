using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Teams.DTOs;
using EyeCamp.Application.Modules.Teams.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Teams.Controllers;

[ApiController]
[Route("api/v1/teams/{teamId:guid}/members")]
public sealed class TeamMembersController(TeamMembershipService membershipService) : ControllerBase
{
    [HttpGet]
    [HasPermission(TeamPermissions.ViewMembers)]
    [ProducesResponseType<IReadOnlyCollection<TeamMemberResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<TeamMemberResponse>>> GetMembers(
        Guid teamId,
        CancellationToken cancellationToken
    ) => Ok(await membershipService.GetMembersAsync(teamId, cancellationToken));

    [HttpPost]
    [HasPermission(TeamPermissions.ManageMembers)]
    [ProducesResponseType<TeamMemberResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TeamMemberResponse>> AddMember(
        Guid teamId,
        AddTeamMemberRequest request,
        CancellationToken cancellationToken
    ) =>
        StatusCode(
            StatusCodes.Status201Created,
            await membershipService.AddMemberAsync(teamId, request, cancellationToken)
        );

    [HttpDelete("{userId:guid}")]
    [HasPermission(TeamPermissions.ManageMembers)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMember(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        await membershipService.RemoveMemberAsync(teamId, userId, cancellationToken);
        return NoContent();
    }

    [HttpPost("replace")]
    [HasPermission(TeamPermissions.ManageMembers)]
    [ProducesResponseType<TeamMemberResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<TeamMemberResponse>> ReplaceMember(
        Guid teamId,
        ReplaceTeamMemberRequest request,
        CancellationToken cancellationToken
    ) => Ok(await membershipService.ReplaceAsync(teamId, request, cancellationToken));
}
