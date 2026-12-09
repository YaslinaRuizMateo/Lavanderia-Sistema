using Lavanderia.Modules.Lavanderia.Repositories;
using Lavanderia.Modules.Lavanderia.Services;

namespace Lavanderia.Modules.Lavanderia;

public static class LavanderiaModule {
    public static IServiceCollection AddLavanderiaModule(this IServiceCollection services) {

        services.AddScoped<OrdenLavanderiaRepository>();
        services.AddScoped<OrdenLavanderiaService>();

        return services;
    }
}