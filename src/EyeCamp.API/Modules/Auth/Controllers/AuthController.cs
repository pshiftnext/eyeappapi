using EyeCamp.Application.Modules.Users.Authentication;
using EyeCamp.Application.Modules.Users.Authentication.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(LoginService loginService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken
    ) => Ok(await loginService.ExecuteAsync(request, cancellationToken));
}
