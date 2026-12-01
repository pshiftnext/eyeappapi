using EyeCamp.Application.Modules.Users.DTOs;
using EyeCamp.Application.Modules.Users.Exceptions;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Modules.Users.Roles;

internal static class RoleMapping
{
    public static RoleName[] ParseAll(IEnumerable<string> codes) =>
        codes
            .Select(code =>
                RoleCodes.TryParse(code, out var role)
                    ? role
                    : throw UserExceptions.InvalidRole(code)
            )
            .ToArray();

    public static RoleResponse ToResponse(RoleName role) =>
        new(RoleCodes.Get(role), RoleDisplayNames.For(role));
}
