using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Users;

namespace EyeCamp.Application.Security.Authorization;

public static class PermissionCatalog
{
    // Add every new module's All here.
    public static IReadOnlyCollection<string> All { get; } =
    [
        .. UserPermissions.All,
        .. TeamPermissions.All,
        .. SchoolPermissions.All,
        .. CampPermissions.All,
        .. StudentPermissions.All,
        .. ScreeningPermissions.All,
    ];
}
