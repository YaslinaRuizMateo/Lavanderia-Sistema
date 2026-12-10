using Lavanderia.Modules.Servicios.Dtos;

namespace Lavanderia.Modules.Lavanderia.Dtos;

public class OrdenLavanderiaResponseDto {
    public Guid Uuid { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string TipoServicio { get; set; } = string.Empty;
    public double PesoKg { get; set; }
    public decimal PrecioTotal { get; set; }
    public List<ServicioResponseDto> Servicios { get; set; } = [];
}