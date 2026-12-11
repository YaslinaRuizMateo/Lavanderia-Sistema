using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Clientes.Dtos;

public class ClienteCreateDto {
  [Required(ErrorMessage = "El nombre es requerido")]
  [MinLength(3, ErrorMessage = "El nombre debe tener mínimo 3 caracteres")]
  public required string Nombre { get; set; }

  [Required(ErrorMessage = "El teléfono es requerido")]
  [MinLength(7, ErrorMessage = "El teléfono debe tener mínimo 7 caracteres")]
  public required string Telefono { get; set; }

  [Required(ErrorMessage = "La dirección es requerida")]
  [MinLength(3, ErrorMessage = "La dirección debe tener mínimo 3 caracteres")]
  public required string Direccion { get; set; }
}