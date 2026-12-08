using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Users;

namespace EyeCamp.Application.Security.Authorization;

public static class PermissionCatalog
{
    // Add every new permission constant here.
    public static IReadOnlyCollection<string> All { get; } =
    [
        UserPermissions.View,
        UserPermissions.Create,
        UserPermissions.Edit,
        UserPermissions.Deactivate,
        UserPermissions.ChangeRole,
        TeamPermissions.View,
        TeamPermissions.Create,
        TeamPermissions.Edit,
        TeamPermissions.Deactivate,
        TeamPermissions.ViewMembers,
        TeamPermissions.ManageMembers,
        TeamPermissions.AccessAllTeams,
        SchoolPermissions.View,
        SchoolPermissions.Create,
        SchoolPermissions.Edit,
        SchoolPermissions.Archive,
        StudentPermissions.View,
        StudentPermissions.Create,
        StudentPermissions.Edit,
        StudentPermissions.Archive,
        StudentPermissions.Import,
        CampPermissions.View,
        CampPermissions.Create,
        CampPermissions.Edit,
        CampPermissions.Start,
        CampPermissions.Cancel,
        CampPermissions.ManageTeams,
        ScreeningPermissions.Stage1Manage,
        ScreeningPermissions.Stage1View,
    ];
}
