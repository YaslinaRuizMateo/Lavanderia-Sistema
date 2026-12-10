using Lavanderia.Data;
using Lavanderia.Modules.Servicios.Entities;

namespace Lavanderia.Modules.Servicios.Repositories;

public class ServicioRepository(AppDbContext dbContext) {
    public readonly AppDbContext _dbContext = dbContext;

    public List<Servicio> ObtenerTodos() {
        return _dbContext.Servicios.ToList();
    }

    public Servicio Crear(Servicio servicio) {
        _dbContext.Add(servicio);
        _dbContext.SaveChanges();

        return servicio;
    }

    public Servicio? ObtenerPorUuid(Guid uuid) {
        return _dbContext.Servicios.FirstOrDefault((s) => s.Uuid == uuid);
    }

    public List<Servicio> ObtenerPorUuids(List<Guid> uuids) {
        return _dbContext.Servicios.Where((s) => uuids.Contains(s.Uuid)).ToList();
    }

    public bool Eliminar(Guid uuid) {
        var servicio = _dbContext.Servicios.FirstOrDefault((s) => s.Uuid == uuid);

        if (servicio is null) {
            return false;
        }

        _dbContext.Servicios.Remove(servicio);
        _dbContext.SaveChanges();

        return true;
    }

    public bool ActualizarParcial(Guid uuid, string? nombre, string? descripcion, decimal? precioBase) {
        var servicio = _dbContext.Servicios.FirstOrDefault((s) => s.Uuid == uuid);

        if (servicio is null) {
            return false;
        }

        if (nombre is not null || descripcion is not null || precioBase is not null) {
            if (nombre is not null) {
                servicio.Nombre = nombre;
            }

            if (descripcion is not null) {
                servicio.Descripcion = descripcion;
            }

            if (precioBase is not null) {
                servicio.PrecioBase = precioBase.Value;
            }

            _dbContext.SaveChanges();
            return true;
        }

        return false;
    }
}