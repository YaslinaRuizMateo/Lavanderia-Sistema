using Lavanderia.Modules.Clientes.Dtos;
using Lavanderia.Modules.Clientes.Repositories;
using Lavanderia.Modules.Servicios.Dtos;
using Lavanderia.Modules.Servicios.Entities;
using Lavanderia.Modules.Servicios.Repositories;

namespace Lavanderia.Modules.Servicios.Services;

public class ServicioService(ServicioRepository servicioRepository, ClienteRepository clienteRepository) {
  public readonly ServicioRepository _servicioRepository = servicioRepository;
  public readonly ClienteRepository _clienteRepository = clienteRepository;

  public List<ServicioResponseDto> FindAll() {
    var servicios = _servicioRepository.FindAll();

    return servicios.Select(s => new ServicioResponseDto() {
      Uuid = s.Uuid,
      NombreCliente = s.NombreCliente,
      Prendas = s.Prendas,
      Telas = s.Telas,
      Cantidad = s.Cantidad,
      TipoServicio = s.TipoServicio,
      Estado = s.Estado,
      Precio = s.Precio,
      Cliente = new ClienteResponseDto() {
        Uuid = s.Cliente.Uuid,
        Nombre = s.Cliente.Nombre,
        Telefono = s.Cliente.Telefono,
        Direccion = s.Cliente.Direccion
      }
    }).ToList();
  }

  public ServicioResponseDto Create(ServicioCreateDto createServicioDto) {
    var cliente = _clienteRepository.FindOne(createServicioDto.ClienteUuid);

    if (cliente is null) {
      throw new Exception("El cliente especificado no existe");
    }

    var servicio = new Servicio() {
      NombreCliente = createServicioDto.NombreCliente,
      Prendas = createServicioDto.Prendas,
      Telas = createServicioDto.Telas,
      Cantidad = createServicioDto.Cantidad,
      TipoServicio = createServicioDto.TipoServicio,
      Estado = createServicioDto.Estado,
      Precio = createServicioDto.Precio,
      ClienteId = cliente.Id,
      Cliente = cliente
    };

    var created = _servicioRepository.Create(servicio);

    return new ServicioResponseDto() {
      Uuid = created.Uuid,
      NombreCliente = created.NombreCliente,
      Prendas = created.Prendas,
      Telas = created.Telas,
      Cantidad = created.Cantidad,
      TipoServicio = created.TipoServicio,
      Estado = created.Estado,
      Precio = created.Precio,
      Cliente = new ClienteResponseDto() {
        Uuid = cliente.Uuid,
        Nombre = cliente.Nombre,
        Telefono = cliente.Telefono,
        Direccion = cliente.Direccion
      }
    };
  }

  public ServicioResponseDto? FindOne(Guid uuid) {
    var servicio = _servicioRepository.FindOne(uuid);

    if (servicio is null) {
      return null;
    }

    return new ServicioResponseDto() {
      Uuid = servicio.Uuid,
      NombreCliente = servicio.NombreCliente,
      Prendas = servicio.Prendas,
      Telas = servicio.Telas,
      Cantidad = servicio.Cantidad,
      TipoServicio = servicio.TipoServicio,
      Estado = servicio.Estado,
      Precio = servicio.Precio,
      Cliente = new ClienteResponseDto() {
        Uuid = servicio.Cliente.Uuid,
        Nombre = servicio.Cliente.Nombre,
        Telefono = servicio.Cliente.Telefono,
        Direccion = servicio.Cliente.Direccion
      }
    };
  }

  public bool Delete(Guid uuid) {
    return _servicioRepository.Delete(uuid);
  }

  public bool Patch(
    Guid uuid,
    string? nombreCliente,
    string? prendas,
    string? telas,
    int? cantidad,
    string? tipoServicio,
    string? estado,
    decimal? precio
  ) {
    return _servicioRepository.Patch(uuid, nombreCliente, prendas, telas, cantidad, tipoServicio, estado, precio);
  }
}