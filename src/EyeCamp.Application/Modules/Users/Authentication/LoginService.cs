using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Users.Authentication.DTOs;
using EyeCamp.Application.Modules.Users.Authentication.Exceptions;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Application.Security.Token;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Users.Authentication;

public sealed class LoginService(
    IEyeCampDbContext dbContext,
    IPasswordHashService passwordHashService,
    ITokenService tokenService
)
{
    public async Task<LoginResponse> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var user = await LoadUserAsync(request.Username.Trim(), cancellationToken);
        if (user is null || !passwordHashService.Verify(request.Password, user.PasswordHash))
        {
            throw AuthExceptions.InvalidCredentials();
        }

        if (!user.IsActive)
        {
            throw AuthExceptions.AccountDeactivated();
        }

        var token = tokenService.Issue(user);
        var responseUser = new AuthenticatedUserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Roles.Select(userRole => RoleMapping.ToResponse(userRole.Role))
                .OrderBy(role => role.Code, StringComparer.Ordinal)
                .ToArray()
        );
        return new LoginResponse(token.Value, token.ExpiresAtUtc, responseUser);
    }

    private Task<EyeCamp.Domain.Modules.Users.User?> LoadUserAsync(
        string username,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Users.Include(user => user.Roles)
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
}
