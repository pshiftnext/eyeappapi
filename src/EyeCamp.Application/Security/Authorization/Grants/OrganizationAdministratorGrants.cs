using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Users;

namespace EyeCamp.Application.Security.Authorization.Grants;

internal static class OrganizationAdministratorGrants
{
    public static IReadOnlyCollection<string> Permissions { get; } =
    [
        .. UserPermissions.All,
        .. TeamPermissions.All,
        .. SchoolPermissions.All,
        .. CampPermissions.All,
        .. StudentPermissions.All,
        .. ScreeningPermissions.ViewUpToStage(2),
    ];
}
