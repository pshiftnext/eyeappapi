namespace EyeCamp.Application.Modules.Teams;

public static class TeamPermissions
{
    public const string View = "teams.view";
    public const string Create = "teams.create";
    public const string Edit = "teams.edit";
    public const string Deactivate = "teams.deactivate";
    public const string ViewMembers = "teams.view-members";
    public const string ManageMembers = "teams.manage-members";
    public const string AccessAllTeams = "teams.access-all-teams";

    public static IReadOnlyList<string> All { get; } =
    [View, Create, Edit, Deactivate, ViewMembers, ManageMembers, AccessAllTeams];

    public static IReadOnlyList<string> ReadOnlyWithScope { get; } =
    [View, ViewMembers, AccessAllTeams];
}
