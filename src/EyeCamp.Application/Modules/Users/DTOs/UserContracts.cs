namespace EyeCamp.Application.Modules.Users.DTOs;

public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    string Username,
    string Email,
    string Password
);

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
    DateTime? UpdatedAt
);
