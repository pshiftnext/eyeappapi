namespace EyeCamp.Application.Modules.Users.DTOs;

public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    string Username,
    string Email,
    string Password,
    IReadOnlyCollection<string> Roles
);

public sealed record UpdateUserRolesRequest(IReadOnlyCollection<string> Roles);

public sealed record RoleResponse(string Code, string DisplayName);

public sealed record UpdateUserRequest(
    string FirstName,
    string LastName,
    string Username,
    string Email
);

public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Username,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<RoleResponse> Roles
);
