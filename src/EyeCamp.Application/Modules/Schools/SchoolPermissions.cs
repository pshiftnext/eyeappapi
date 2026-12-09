namespace EyeCamp.Application.Modules.Schools;

public static class SchoolPermissions
{
    public const string View = "schools.view";
    public const string Create = "schools.create";
    public const string Edit = "schools.edit";
    public const string Archive = "schools.archive";

    public static IReadOnlyList<string> All { get; } = [View, Create, Edit, Archive];

    public static IReadOnlyList<string> ReadOnly { get; } = [View];
}
