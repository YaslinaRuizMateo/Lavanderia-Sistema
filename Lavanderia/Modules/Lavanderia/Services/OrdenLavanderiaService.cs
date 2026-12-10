using Lavanderia.Modules.Lavanderia.Dtos;
using Lavanderia.Modules.Lavanderia.Entities;
using Lavanderia.Modules.Lavanderia.Repositories;
using Lavanderia.Modules.Servicios.Dtos;
using Lavanderia.Modules.Servicios.Entities;
using Lavanderia.Modules.Servicios.Repositories;

namespace Lavanderia.Modules.Lavanderia.Services;

public class OrdenLavanderiaService(
    OrdenLavanderiaRepository ordenLavanderiaRepository,
    ServicioRepository servicioRepository) {
    public readonly OrdenLavanderiaRepository _ordenLavanderiaRepository = ordenLavanderiaRepository;
    public readonly ServicioRepository _servicioRepository = servicioRepository;

    public List<OrdenLavanderiaResponseDto> ObtenerTodas() {
        var ordenes = _ordenLavanderiaRepository.ObtenerTodas();

        return ordenes.Select(o => new OrdenLavanderiaResponseDto() {
            Uuid = o.Uuid,
            NombreCliente = o.NombreCliente,
            TipoServicio = o.TipoServicio,
            PesoKg = o.PesoKg,
            PrecioTotal = o.PrecioTotal,
            Servicios = o.OrdenServicios
                .Select(os => new ServicioResponseDto() {
                    Uuid = os.Servicio.Uuid,
                    Nombre = os.Servicio.Nombre,
                    Descripcion = os.Servicio.Descripcion,
                    PrecioBase = os.Servicio.PrecioBase
                }).ToList()
        }).ToList();
    }

    public OrdenLavanderiaResponseDto Crear(CrearOrdenLavanderiaDto crearOrdenDto) {
        var servicios = _servicioRepository.ObtenerPorUuids(crearOrdenDto.ServiciosUuid);

        if (servicios.Count < 1) {
            throw new Exception("Uno o más servicios no existen");
        }

        var orden = new OrdenLavanderia() {
            NombreCliente = crearOrdenDto.NombreCliente,
            TipoServicio = crearOrdenDto.TipoServicio,
            PesoKg = crearOrdenDto.PesoKg,
            PrecioTotal = crearOrdenDto.PrecioTotal
        };

        foreach (Servicio servicio in servicios) {
            orden.OrdenServicios.Add(new OrdenServicio() {
                ServicioId = servicio.Id,
                Servicio = servicio
            });
        }

        var created = _ordenLavanderiaRepository.Crear(orden);

        return new OrdenLavanderiaResponseDto() {
            Uuid = created.Uuid,
            NombreCliente = created.NombreCliente,
            TipoServicio = created.TipoServicio,
            PesoKg = created.PesoKg,
            PrecioTotal = created.PrecioTotal,
            Servicios = created.OrdenServicios.Select(os => new ServicioResponseDto() {
                Uuid = os.Servicio.Uuid,
                Nombre = os.Servicio.Nombre,
                Descripcion = os.Servicio.Descripcion,
                PrecioBase = os.Servicio.PrecioBase
            }).ToList()
        };
    }

    public OrdenLavanderiaResponseDto? ObtenerPorUuid(Guid uuid) {
        var orden = _ordenLavanderiaRepository.ObtenerPorUuid(uuid);

        if (orden is null) {
            return null;
        }

        return new OrdenLavanderiaResponseDto() {
            Uuid = orden.Uuid,
            NombreCliente = orden.NombreCliente,
            TipoServicio = orden.TipoServicio,
            PesoKg = orden.PesoKg,
            PrecioTotal = orden.PrecioTotal,
            Servicios = orden.OrdenServicios.Select(os => new ServicioResponseDto() {
                Uuid = os.Servicio.Uuid,
                Nombre = os.Servicio.Nombre,
                Descripcion = os.Servicio.Descripcion,
                PrecioBase = os.Servicio.PrecioBase
            }).ToList()
        };
    }

    public bool Eliminar(Guid uuid) {
        return _ordenLavanderiaRepository.Eliminar(uuid);
    }

    public bool ActualizarParcial(Guid uuid, string? nombreCliente, string? tipoServicio, double? pesoKg, decimal? precioTotal) {
        return _ordenLavanderiaRepository.ActualizarParcial(uuid, nombreCliente, tipoServicio, pesoKg, precioTotal);
    }
}