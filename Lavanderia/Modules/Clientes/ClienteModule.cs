using Lavanderia.Modules.Clientes.Repositories;
using Lavanderia.Modules.Clientes.Services;

namespace Lavanderia.Modules.Clientes;

public static class ClienteModule {
  public static IServiceCollection AddClienteModule(this IServiceCollection services) {
    services.AddScoped<ClienteRepository>();
    services.AddScoped<ClienteService>();

    return services;
  }
}