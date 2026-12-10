using Lavanderia.Modules.Servicios.Repositories;
using Lavanderia.Modules.Servicios.Services;

namespace Lavanderia.Modules.Servicios;

public static class ServicioModule {
    public static IServiceCollection AddServicioModule(this IServiceCollection services) {
        services.AddScoped<ServicioRepository>();
        services.AddScoped<ServicioService>();

        return services;
    }
}