using EyeCamp.Application.Modules.Users.DTOs;

namespace EyeCamp.Application.Modules.Users.Authentication.DTOs;

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthenticatedUserResponse User
);

public sealed record AuthenticatedUserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    IReadOnlyCollection<RoleResponse> Roles
);
