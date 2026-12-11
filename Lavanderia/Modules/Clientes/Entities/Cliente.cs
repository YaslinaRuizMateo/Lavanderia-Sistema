using Lavanderia.Modules.Servicios.Entities;

namespace Lavanderia.Modules.Clientes.Entities;

public class Cliente {
  public int Id { get; set; }
  public Guid Uuid { get; set; }
  public required string Nombre { get; set; }
  public required string Telefono { get; set; }
  public required string Direccion { get; set; }

  public ICollection<Servicio> Servicios { get; set; } = [];
}