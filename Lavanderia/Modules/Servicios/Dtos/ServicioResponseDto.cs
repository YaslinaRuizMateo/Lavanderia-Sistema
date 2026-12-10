namespace Lavanderia.Modules.Servicios.Dtos;

public class ServicioResponseDto {
    public Guid Uuid { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioBase { get; set; }
}