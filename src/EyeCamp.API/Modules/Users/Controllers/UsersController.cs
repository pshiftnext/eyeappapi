using EyeCamp.API.Security;
using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Modules.Users.DTOs;
using EyeCamp.Application.Modules.Users.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Users.Controllers;

[ApiController]
[Route("api/v1/users")]
public sealed class UsersController(UserService userService) : ControllerBase
{
    [HttpPost]
    [HasPermission(UserPermissions.Create)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Create(
        CreateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var user = await userService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpGet]
    [HasPermission(UserPermissions.View)]
    [ProducesResponseType<PagedResult<UserResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UserResponse>>> GetPage(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken = default
    ) => Ok(await userService.GetPageAsync(request.Page, request.PageSize, cancellationToken));

    [HttpGet("{id:guid}")]
    [HasPermission(UserPermissions.View)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> Get(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await userService.GetAsync(id, cancellationToken));

    [HttpPut("{id:guid}")]
    [HasPermission(UserPermissions.Edit)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Update(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken
    ) => Ok(await userService.UpdateAsync(id, request, cancellationToken));

    [HttpPut("{id:guid}/roles")]
    [HasPermission(UserPermissions.ChangeRole)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> UpdateRoles(
        Guid id,
        UpdateUserRolesRequest request,
        CancellationToken cancellationToken
    ) => Ok(await userService.UpdateRolesAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    [HasPermission(UserPermissions.Deactivate)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await userService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
