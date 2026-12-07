namespace EyeCamp.Application.Modules.Students.Import;

public static class StudentImportLimits
{
    public const int MaximumFileBytes = 5 * 1024 * 1024;
    public const int MaximumRows = 5000;
    public const int PreviewPageSize = 50;
}
