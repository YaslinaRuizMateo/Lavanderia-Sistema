using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Lavanderia.Dtos;

public class ActualizarOrdenLavanderiaDto {
    [MinLength(3, ErrorMessage = "El nombre del cliente debe tener más de tres caracteres")]
    public string? NombreCliente { get; set; }

    [MinLength(3, ErrorMessage = "El tipo de servicio debe tener más de tres caracteres")]
    public string? TipoServicio { get; set; }

    [Range(0.1, 500, ErrorMessage = "El peso debe ser mayor a 0")]
    public double? PesoKg { get; set; }

    [Range(1, 100000, ErrorMessage = "El precio total debe ser mayor a 0")]
    public decimal? PrecioTotal { get; set; }
}