using Lavanderia.Modules.Clientes.Dtos;

namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioResponseDto {
  public Guid Uuid { get; set; }
  public string NombreCliente { get; set; } = string.Empty;
  public string Prendas { get; set; } = string.Empty;
  public string Telas { get; set; } = string.Empty;
  public int Cantidad { get; set; }
  public string TipoServicio { get; set; } = string.Empty;
  public string Estado { get; set; } = string.Empty;
  public decimal Precio { get; set; }
  public ClienteResponseDto Cliente { get; set; } = null!;
}