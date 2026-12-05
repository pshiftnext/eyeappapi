using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Camps.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Camps.Controllers;

[ApiController]
[Route("api/camps/{campId:guid}/teams")]
public sealed class CampTeamsController(CampTeamService campTeamService) : ControllerBase
{
    [HttpGet]
    [HasPermission(CampPermissions.View)]
    public async Task<ActionResult<IReadOnlyCollection<CampTeamResponse>>> List(
        Guid campId,
        CancellationToken cancellationToken
    ) => Ok(await campTeamService.ListAsync(campId, cancellationToken));

    [HttpPost]
    [HasPermission(CampPermissions.ManageTeams)]
    [ProducesResponseType<CampTeamResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CampTeamResponse>> Assign(
        Guid campId,
        AssignTeamRequest request,
        CancellationToken cancellationToken
    ) =>
        StatusCode(
            StatusCodes.Status201Created,
            await campTeamService.AssignAsync(campId, request, cancellationToken)
        );

    [HttpDelete("{teamId:guid}")]
    [HasPermission(CampPermissions.ManageTeams)]
    public async Task<IActionResult> Unassign(
        Guid campId,
        Guid teamId,
        CancellationToken cancellationToken
    )
    {
        await campTeamService.UnassignAsync(campId, teamId, cancellationToken);
        return NoContent();
    }
}
