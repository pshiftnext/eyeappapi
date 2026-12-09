namespace EyeCamp.Application.Modules.Screening;

public static class ScreeningPermissions
{
    public const string Stage1Manage = "screening.stage1.manage";
    public const string Stage1View = "screening.stage1.view";

    private static readonly IReadOnlyList<string> StageManagePermissions = [Stage1Manage];
    private static readonly IReadOnlyList<string> StageViewPermissions = [Stage1View];

    public static IReadOnlyList<string> All { get; } = [Stage1Manage, Stage1View];

    public static string ManageStage(int stage) => GetPermission(StageManagePermissions, stage);

    public static IReadOnlyList<string> ViewUpToStage(int stage)
    {
        ValidateStage(StageViewPermissions, stage);
        return StageViewPermissions.Take(stage).ToArray();
    }

    private static string GetPermission(IReadOnlyList<string> permissions, int stage)
    {
        ValidateStage(permissions, stage);
        return permissions[stage - 1];
    }

    private static void ValidateStage(IReadOnlyList<string> permissions, int stage)
    {
        if (stage < 1 || stage > permissions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(stage));
        }
    }
}
