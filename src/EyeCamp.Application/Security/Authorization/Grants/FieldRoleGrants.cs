using EyeCamp.Application.Modules.Screening;

namespace EyeCamp.Application.Security.Authorization.Grants;

internal static class FieldRoleGrants
{
    public static IReadOnlyCollection<string> RegistrationOperator { get; } =
    [ScreeningPermissions.ManageStage(1), .. ScreeningPermissions.ViewUpToStage(1)];

    public static IReadOnlyCollection<string> VisionTechnician { get; } =
    [ScreeningPermissions.ManageStage(2), .. ScreeningPermissions.ViewUpToStage(2)];

    public static IReadOnlyCollection<string> Doctor { get; } =
    [ScreeningPermissions.ManageStage(3), .. ScreeningPermissions.ViewUpToStage(3)];

    public static IReadOnlyCollection<string> PrescriptionSpecialist { get; } =
    [ScreeningPermissions.Stage4Manage, .. ScreeningPermissions.ViewUpToStage(4)];
}
