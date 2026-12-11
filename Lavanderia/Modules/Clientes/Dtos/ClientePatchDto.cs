using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Clientes.Dtos;

public class ClientePatchDto {
  [MinLength(3, ErrorMessage = "El nombre debe tener más de tres caracteres")]
  public string? Nombre { get; set; }

  [MinLength(7, ErrorMessage = "El teléfono debe tener más de siete caracteres")]
  public string? Telefono { get; set; }

  [MinLength(3, ErrorMessage = "La dirección debe tener más de tres caracteres")]
  public string? Direccion { get; set; }
}