using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioCreateDto {
  [Required(ErrorMessage = "El nombre del cliente es requerido")]
  [MinLength(3, ErrorMessage = "El nombre del cliente debe tener mínimo 3 caracteres")]
  public required string NombreCliente { get; set; }

  [Required(ErrorMessage = "Las prendas son requeridas")]
  [MinLength(3, ErrorMessage = "Las prendas deben tener mínimo 3 caracteres")]
  public required string Prendas { get; set; }

  [Required(ErrorMessage = "Las telas son requeridas")]
  [MinLength(3, ErrorMessage = "Las telas deben tener mínimo 3 caracteres")]
  public required string Telas { get; set; }

  [Range(1, 500, ErrorMessage = "La cantidad debe ser mayor a 0")]
  public int Cantidad { get; set; }

  [Required(ErrorMessage = "El tipo de servicio es requerido")]
  [MinLength(3, ErrorMessage = "El tipo de servicio debe tener mínimo 3 caracteres")]
  public required string TipoServicio { get; set; }

  [Required(ErrorMessage = "El estado es requerido")]
  [MinLength(3, ErrorMessage = "El estado debe tener mínimo 3 caracteres")]
  public required string Estado { get; set; }

  [Range(1, 100000, ErrorMessage = "El precio debe ser mayor a 0")]
  public decimal Precio { get; set; }

  [Required(ErrorMessage = "Debe especificar el UUID del cliente")]
  public Guid ClienteUuid { get; set; }
}