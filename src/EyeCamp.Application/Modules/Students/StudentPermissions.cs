namespace EyeCamp.Application.Modules.Students;

public static class StudentPermissions
{
    public const string View = "students.view";
    public const string Create = "students.create";
    public const string Edit = "students.edit";
    public const string Archive = "students.archive";
    public const string Import = "students.import";

    public static IReadOnlyList<string> All { get; } = [View, Create, Edit, Archive, Import];
}
