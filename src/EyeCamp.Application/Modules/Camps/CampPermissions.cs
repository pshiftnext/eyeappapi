namespace EyeCamp.Application.Modules.Camps;

public static class CampPermissions
{
    public const string View = "camps.view";
    public const string Create = "camps.create";
    public const string Edit = "camps.edit";
    public const string Start = "camps.start";
    public const string Cancel = "camps.cancel";
    public const string ManageTeams = "camps.manage-teams";

    public static IReadOnlyList<string> All { get; } =
    [View, Create, Edit, Start, Cancel, ManageTeams];
}
