using Lavanderia.Modules.Servicios.Dtos;
using Lavanderia.Modules.Servicios.Entities;
using Lavanderia.Modules.Servicios.Repositories;

namespace Lavanderia.Modules.Servicios.Services;

public class ServicioService(ServicioRepository servicioRepository) {
    public readonly ServicioRepository _servicioRepository = servicioRepository;

    public List<ServicioResponseDto> ObtenerTodos() {
        var servicios = _servicioRepository.ObtenerTodos();

        return servicios.Select(s => new ServicioResponseDto() {
            Uuid = s.Uuid,
            Nombre = s.Nombre,
            Descripcion = s.Descripcion,
            PrecioBase = s.PrecioBase
        }).ToList();
    }

    public ServicioResponseDto Crear(ServicioCreateDto servicioDto) {
        var servicio = new Servicio() {
            Nombre = servicioDto.Nombre,
            Descripcion = servicioDto.Descripcion,
            PrecioBase = servicioDto.PrecioBase
        };

        var created = _servicioRepository.Crear(servicio);

        return new ServicioResponseDto() {
            Uuid = created.Uuid,
            Nombre = created.Nombre,
            Descripcion = created.Descripcion,
            PrecioBase = created.PrecioBase
        };
    }

    public ServicioResponseDto? ObtenerPorUuid(Guid uuid) {
        var servicio = _servicioRepository.ObtenerPorUuid(uuid);

        if (servicio is null) {
            return null;
        }

        return new ServicioResponseDto() {
            Uuid = servicio.Uuid,
            Nombre = servicio.Nombre,
            Descripcion = servicio.Descripcion,
            PrecioBase = servicio.PrecioBase
        };
    }

    public bool Eliminar(Guid uuid) {
        return _servicioRepository.Eliminar(uuid);
    }

    public bool ActualizarParcial(Guid uuid, string? nombre, string? descripcion, decimal? precioBase) {
        return _servicioRepository.ActualizarParcial(uuid, nombre, descripcion, precioBase);
    }
}