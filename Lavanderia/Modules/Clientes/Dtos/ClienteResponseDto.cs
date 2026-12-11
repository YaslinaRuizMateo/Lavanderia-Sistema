namespace Lavanderia.Modules.Clientes.Dtos;

public class ClienteResponseDto {
  public Guid Uuid { get; set; }
  public string Nombre { get; set; } = string.Empty;
  public string Telefono { get; set; } = string.Empty;
  public string Direccion { get; set; } = string.Empty;
  public List<ClienteServicioDto> Servicios { get; set; } = [];
}

public class ClienteServicioDto {
  public Guid Uuid { get; set; }
  public string Prendas { get; set; } = string.Empty;
  public string Telas { get; set; } = string.Empty;
  public int Cantidad { get; set; }
  public string TipoServicio { get; set; } = string.Empty;
  public string Estado { get; set; } = string.Empty;
  public decimal Precio { get; set; }
}