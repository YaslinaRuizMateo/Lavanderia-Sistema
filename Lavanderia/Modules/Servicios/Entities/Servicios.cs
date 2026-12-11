using Lavanderia.Modules.Clientes.Entities;

namespace Lavanderia.Modules.Servicios.Entities;

public class Servicio {
  public int Id { get; set; }
  public Guid Uuid { get; set; }
  public required string NombreCliente { get; set; }
  public required string Prendas { get; set; }
  public required string Telas { get; set; }
  public int Cantidad { get; set; }
  public required string TipoServicio { get; set; }
  public required string Estado { get; set; }
  public decimal Precio { get; set; }

  public int ClienteId { get; set; }
  public Cliente Cliente { get; set; } = null!;
}
