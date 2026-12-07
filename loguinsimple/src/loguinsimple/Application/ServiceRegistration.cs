using loguinsimple.Application.Interfaces;
using loguinsimple.Application.Services;

namespace loguinsimple.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductosService, ProductosService>();
        return services;
    }
}