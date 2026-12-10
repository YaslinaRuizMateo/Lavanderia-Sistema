using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Modules.Lavanderia.Dtos;

public class CrearOrdenLavanderiaDto {
    [Required(ErrorMessage = "El nombre del cliente es requerido")]
    [MinLength(3, ErrorMessage = "El nombre del cliente debe tener mínimo 3 caracteres")]
    public required string NombreCliente { get; set; }

    [Required(ErrorMessage = "El tipo de servicio es requerido")]
    [MinLength(3, ErrorMessage = "El tipo de servicio debe tener mínimo 3 caracteres")]
    public required string TipoServicio { get; set; }

    [Range(0.1, 500, ErrorMessage = "El peso debe ser mayor a 0")]
    public double PesoKg { get; set; }

    [Range(1, 100000, ErrorMessage = "El precio total debe ser mayor a 0")]
    public decimal PrecioTotal { get; set; }

    [Required(ErrorMessage = "Debe especificar el / los servicios")]
    [MinLength(1, ErrorMessage = "Debe asignar por lo menos un servicio")]
    public required List<Guid> ServiciosUuid { get; set; } = [];
}