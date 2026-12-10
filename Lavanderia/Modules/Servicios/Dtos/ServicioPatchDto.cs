using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioPatchDto {
    [MinLength(3, ErrorMessage = "El nombre debe tener más de tres caracteres")]
    public string? Nombre { get; set; }

    [MinLength(3, ErrorMessage = "La descripción debe tener más de tres caracteres")]
    public string? Descripcion { get; set; }

    [Range(1, 100000, ErrorMessage = "El precio base debe ser mayor a 0")]
    public decimal? PrecioBase { get; set; }
}