using EyeCamp.Application.Modules.Organizations.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Organizations.DependencyInjection;

public static class OrganizationsServiceCollectionExtensions
{
    public static IServiceCollection AddOrganizations(this IServiceCollection services)
    {
        services.AddScoped<OrganizationService>();
        return services;
    }
}
