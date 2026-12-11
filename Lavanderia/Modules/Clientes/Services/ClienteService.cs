using Lavanderia.Modules.Clientes.Dtos;
using Lavanderia.Modules.Clientes.Entities;
using Lavanderia.Modules.Clientes.Repositories;

namespace Lavanderia.Modules.Clientes.Services;

public class ClienteService(ClienteRepository clienteRepository) {
  public readonly ClienteRepository _clienteRepository = clienteRepository;

  public List<ClienteResponseDto> FindAll() {
    var clientes = _clienteRepository.FindAll();

    return clientes.Select(c => new ClienteResponseDto() {
      Uuid = c.Uuid,
      Nombre = c.Nombre,
      Telefono = c.Telefono,
      Direccion = c.Direccion,
      Servicios = c.Servicios.Select(s => new ClienteServicioDto() {
        Uuid = s.Uuid,
        Prendas = s.Prendas,
        Telas = s.Telas,
        Cantidad = s.Cantidad,
        TipoServicio = s.TipoServicio,
        Estado = s.Estado,
        Precio = s.Precio
      }).ToList()
    }).ToList();
  }

  public ClienteResponseDto Create(ClienteCreateDto createClienteDto) {
    var cliente = new Cliente() {
      Nombre = createClienteDto.Nombre,
      Telefono = createClienteDto.Telefono,
      Direccion = createClienteDto.Direccion
    };

    var created = _clienteRepository.Create(cliente);

    return new ClienteResponseDto() {
      Uuid = created.Uuid,
      Nombre = created.Nombre,
      Telefono = created.Telefono,
      Direccion = created.Direccion
    };
  }

  public ClienteResponseDto? FindOne(Guid uuid) {
    var cliente = _clienteRepository.FindOne(uuid);

    if (cliente is null) {
      return null;
    }

    return new ClienteResponseDto() {
      Uuid = cliente.Uuid,
      Nombre = cliente.Nombre,
      Telefono = cliente.Telefono,
      Direccion = cliente.Direccion,
      Servicios = cliente.Servicios.Select(s => new ClienteServicioDto() {
        Uuid = s.Uuid,
        Prendas = s.Prendas,
        Telas = s.Telas,
        Cantidad = s.Cantidad,
        TipoServicio = s.TipoServicio,
        Estado = s.Estado,
        Precio = s.Precio
      }).ToList()
    };
  }

  public bool Delete(Guid uuid) {
    return _clienteRepository.Delete(uuid);
  }

  public bool Patch(Guid uuid, string? nombre, string? telefono, string? direccion) {
    return _clienteRepository.Patch(uuid, nombre, telefono, direccion);
  }
}