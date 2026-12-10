namespace EyeCamp.Application.Modules.Screening;

public static class ScreeningPermissions
{
    public const string Stage1Manage = "screening.stage1.manage";
    public const string Stage1View = "screening.stage1.view";
    public const string Stage2Manage = "screening.stage2.manage";
    public const string Stage2View = "screening.stage2.view";
    public const string Stage3Manage = "screening.stage3.manage";
    public const string Stage3View = "screening.stage3.view";

    private static readonly IReadOnlyList<string> StageManagePermissions =
    [
        Stage1Manage,
        Stage2Manage,
        Stage3Manage,
    ];
    private static readonly IReadOnlyList<string> StageViewPermissions =
    [
        Stage1View,
        Stage2View,
        Stage3View,
    ];

    public static IReadOnlyList<string> All { get; } =
    [Stage1Manage, Stage1View, Stage2Manage, Stage2View, Stage3Manage, Stage3View];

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
