using EyeCamp.Application.Modules.Schools.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Schools.DependencyInjection;

public static class SchoolsServiceCollectionExtensions
{
    public static IServiceCollection AddSchools(this IServiceCollection services)
    {
        services.AddScoped<SchoolService>();
        services.AddScoped<ISchoolLookup, SchoolLookup>();
        return services;
    }
}
