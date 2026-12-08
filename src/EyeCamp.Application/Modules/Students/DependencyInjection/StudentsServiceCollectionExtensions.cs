using EyeCamp.Application.Modules.Students.Import.Services;
using EyeCamp.Application.Modules.Students.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Students.DependencyInjection;

public static class StudentsServiceCollectionExtensions
{
    public static IServiceCollection AddStudents(this IServiceCollection services)
    {
        services.AddScoped<StudentService>();
        services.AddScoped<IStudentDirectory, StudentDirectory>();
        services.AddScoped<StudentImportService>();
        return services;
    }
}
