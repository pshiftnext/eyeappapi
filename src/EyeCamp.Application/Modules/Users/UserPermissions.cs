namespace EyeCamp.Application.Modules.Users;

public static class UserPermissions
{
    public const string View = "users.view";
    public const string Create = "users.create";
    public const string Edit = "users.edit";
    public const string Deactivate = "users.deactivate";
    public const string ChangeRole = "users.change-role";

    public static IReadOnlyList<string> All { get; } = [View, Create, Edit, Deactivate, ChangeRole];
}
