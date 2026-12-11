using Lavanderia.Data;
using Lavanderia.Modules.Servicios.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lavanderia.Modules.Servicios.Repositories;

public class ServicioRepository(AppDbContext dbContext) {
  public readonly AppDbContext _dbContext = dbContext;

  public List<Servicio> FindAll() {
    return _dbContext.Servicios
    .Include(s => s.Cliente)
    .ToList();
  }

  public Servicio Create(Servicio servicio) {
    _dbContext.Add(servicio);
    _dbContext.SaveChanges();

    return servicio;
  }

  public Servicio? FindOne(Guid uuid) {
    return _dbContext.Servicios
    .Include(s => s.Cliente)
    .FirstOrDefault((s) => s.Uuid == uuid);
  }

  public bool Delete(Guid uuid) {
    var servicio = _dbContext.Servicios.FirstOrDefault((s) => s.Uuid == uuid);

    if (servicio is null) {
      return false;
    }

    _dbContext.Servicios.Remove(servicio);
    _dbContext.SaveChanges();

    return true;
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
    var servicio = _dbContext.Servicios.FirstOrDefault((s) => s.Uuid == uuid);

    if (servicio is null) {
      return false;
    }

    if (nombreCliente is not null || prendas is not null || telas is not null ||
        cantidad is not null || tipoServicio is not null || estado is not null || precio is not null) {
      if (nombreCliente is not null) servicio.NombreCliente = nombreCliente;
      if (prendas is not null) servicio.Prendas = prendas;
      if (telas is not null) servicio.Telas = telas;
      if (cantidad is not null) servicio.Cantidad = cantidad.Value;
      if (tipoServicio is not null) servicio.TipoServicio = tipoServicio;
      if (estado is not null) servicio.Estado = estado;
      if (precio is not null) servicio.Precio = precio.Value;

      _dbContext.SaveChanges();
      return true;
    }

    return false;
  }
}