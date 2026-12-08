using EyeCamp.Application.Modules.Camps.DependencyInjection;
using EyeCamp.Application.Modules.Organizations.DependencyInjection;
using EyeCamp.Application.Modules.Schools.DependencyInjection;
using EyeCamp.Application.Modules.Screening.DependencyInjection;
using EyeCamp.Application.Modules.Students.DependencyInjection;
using EyeCamp.Application.Modules.Teams.DependencyInjection;
using EyeCamp.Application.Modules.Users.DependencyInjection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(
            typeof(ApplicationServiceCollectionExtensions).Assembly,
            includeInternalTypes: true
        );
        services.AddOrganizations();
        services.AddUsers();
        services.AddTeams();
        services.AddSchools();
        services.AddStudents();
        services.AddCamps();
        services.AddScreening();

        return services;
    }
}
