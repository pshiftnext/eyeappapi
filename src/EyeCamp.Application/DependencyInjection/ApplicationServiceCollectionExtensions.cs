using EyeCamp.Application.Modules.Organizations.Services;
using EyeCamp.Application.Modules.Teams.DependencyInjection;
using EyeCamp.Application.Modules.Users.Authentication;
using EyeCamp.Application.Modules.Users.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ApplicationServiceCollectionExtensions).Assembly);
        services.AddScoped<OrganizationService>();
        services.AddScoped<UserService>();
        services.AddScoped<LoginService>();
        services.AddTeams();

        return services;
    }
}
