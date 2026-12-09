using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;

namespace EyeCamp.Application.Security.Authorization.Grants;

internal static class CampCoordinatorGrants
{
    public static IReadOnlyCollection<string> Permissions { get; } =
    [
        .. TeamPermissions.ReadOnlyWithScope,
        .. SchoolPermissions.ReadOnly,
        .. CampPermissions.All,
        .. StudentPermissions.All,
    ];
}
