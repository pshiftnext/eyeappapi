using EyeCamp.Application.Modules.Users.Authentication;
using EyeCamp.Application.Modules.Users.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Users.DependencyInjection;

public static class UsersServiceCollectionExtensions
{
    public static IServiceCollection AddUsers(this IServiceCollection services)
    {
        services.AddScoped<UserService>();
        services.AddScoped<LoginService>();
        services.AddScoped<IUserLookup, UserLookup>();
        return services;
    }
}
