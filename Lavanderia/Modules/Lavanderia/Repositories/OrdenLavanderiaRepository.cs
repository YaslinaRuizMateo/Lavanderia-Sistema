using Lavanderia.Data;
using Lavanderia.Modules.Lavanderia.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lavanderia.Modules.Lavanderia.Repositories;

public class OrdenLavanderiaRepository(AppDbContext dbContext) {
    public readonly AppDbContext _dbContext = dbContext;

    public List<OrdenLavanderia> ObtenerTodas() {
        return _dbContext.OrdenesLavanderia
            .Include(o => o.OrdenServicios)
            .ThenInclude(os => os.Servicio)
            .ToList();
    }

    public OrdenLavanderia Crear(OrdenLavanderia orden) {
        _dbContext.Add(orden);
        _dbContext.SaveChanges();

        return orden;
    }

    public OrdenLavanderia? ObtenerPorUuid(Guid uuid) {
        return _dbContext.OrdenesLavanderia
            .Include(o => o.OrdenServicios)
            .ThenInclude(os => os.Servicio)
            .FirstOrDefault((o) => o.Uuid == uuid);
    }

    public bool Eliminar(Guid uuid) {
        var orden = _dbContext.OrdenesLavanderia.FirstOrDefault((o) => o.Uuid == uuid);

        if (orden is null) {
            return false;
        }

        _dbContext.OrdenesLavanderia.Remove(orden);
        _dbContext.SaveChanges();

        return true;
    }

    public bool ActualizarParcial(Guid uuid, string? nombreCliente, string? tipoServicio, double? pesoKg, decimal? precioTotal) {
        var orden = _dbContext.OrdenesLavanderia.FirstOrDefault((o) => o.Uuid == uuid);

        if (orden is null) {
            return false;
        }

        if (nombreCliente is not null || tipoServicio is not null || pesoKg is not null || precioTotal is not null) {
            if (nombreCliente is not null) {
                orden.NombreCliente = nombreCliente;
            }

            if (tipoServicio is not null) {
                orden.TipoServicio = tipoServicio;
            }

            if (pesoKg is not null) {
                orden.PesoKg = pesoKg.Value;
            }

            if (precioTotal is not null) {
                orden.PrecioTotal = precioTotal.Value;
            }

            _dbContext.SaveChanges();
            return true;
        }

        return false;
    }
}