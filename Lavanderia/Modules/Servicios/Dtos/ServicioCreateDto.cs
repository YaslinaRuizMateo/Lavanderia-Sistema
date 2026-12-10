using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioCreateDto {
    [Required(ErrorMessage = "El nombre del servicio es requerido")]
    [MinLength(3, ErrorMessage = "El nombre debe tener mínimo 3 caracteres")]
    public required string Nombre { get; set; }

    [Required(ErrorMessage = "La descripción es requerida")]
    [MinLength(3, ErrorMessage = "La descripción debe tener mínimo 3 caracteres")]
    public required string Descripcion { get; set; }

    [Range(1, 100000, ErrorMessage = "El precio base debe ser mayor a 0")]
    public decimal PrecioBase { get; set; }
}