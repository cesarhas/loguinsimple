using loguinsimple.Application.Interfaces;
using loguinsimple.Application.Services;

namespace loguinsimple.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}