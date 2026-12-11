using Lavanderia.Data;
using Lavanderia.Modules.Clientes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lavanderia.Modules.Clientes.Repositories;

public class ClienteRepository(AppDbContext dbContext) {
  public readonly AppDbContext _dbContext = dbContext;

  public List<Cliente> FindAll() {
    return _dbContext.Clientes
    .Include(c => c.Servicios)
    .ToList();
  }

  public Cliente Create(Cliente cliente) {
    _dbContext.Add(cliente);
    _dbContext.SaveChanges();

    return cliente;
  }

  public Cliente? FindOne(Guid uuid) {
    return _dbContext.Clientes
    .Include(c => c.Servicios)
    .FirstOrDefault((c) => c.Uuid == uuid);
  }

  public bool Delete(Guid uuid) {
    var cliente = _dbContext.Clientes.FirstOrDefault((c) => c.Uuid == uuid);

    if (cliente is null) {
      return false;
    }

    _dbContext.Clientes.Remove(cliente);
    _dbContext.SaveChanges();

    return true;
  }

  public bool Patch(Guid uuid, string? nombre, string? telefono, string? direccion) {
    var cliente = _dbContext.Clientes.FirstOrDefault((c) => c.Uuid == uuid);

    if (cliente is null) {
      return false;
    }

    if (nombre is not null || telefono is not null || direccion is not null) {
      if (nombre is not null) cliente.Nombre = nombre;
      if (telefono is not null) cliente.Telefono = telefono;
      if (direccion is not null) cliente.Direccion = direccion;

      _dbContext.SaveChanges();
      return true;
    }

    return false;
  }
}