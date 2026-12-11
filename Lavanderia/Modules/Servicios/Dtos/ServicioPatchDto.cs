using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioPatchDto {
  [MinLength(3, ErrorMessage = "El nombre del cliente debe tener más de tres caracteres")]
  public string? NombreCliente { get; set; }

  [MinLength(3, ErrorMessage = "Las prendas deben tener más de tres caracteres")]
  public string? Prendas { get; set; }

  [MinLength(3, ErrorMessage = "Las telas deben tener más de tres caracteres")]
  public string? Telas { get; set; }

  [Range(1, 500, ErrorMessage = "La cantidad debe ser mayor a 0")]
  public int? Cantidad { get; set; }

  [MinLength(3, ErrorMessage = "El tipo de servicio debe tener más de tres caracteres")]
  public string? TipoServicio { get; set; }

  [MinLength(3, ErrorMessage = "El estado debe tener más de tres caracteres")]
  public string? Estado { get; set; }

  [Range(1, 100000, ErrorMessage = "El precio debe ser mayor a 0")]
  public decimal? Precio { get; set; }
}