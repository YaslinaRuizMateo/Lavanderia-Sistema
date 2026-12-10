namespace Lavanderia.Modules.Lavanderia.Entities;

public class OrdenLavanderia {
    public Guid Uuid { get; set; }
    public int Id { get; set; }
    public required string NombreCliente { get; set; }
    public required string TipoServicio { get; set; }
    public double PesoKg { get; set; }
    public decimal PrecioTotal { get; set; }
    public ICollection<OrdenServicio> OrdenServicios = [];
}