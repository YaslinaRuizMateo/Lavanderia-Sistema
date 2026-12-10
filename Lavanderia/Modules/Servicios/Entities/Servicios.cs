using Lavanderia.Modules.Lavanderia.Entities;

namespace Lavanderia.Modules.Servicios.Entities;

public class Servicio {
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public required string Nombre { get; set; }
    public required string Descripcion { get; set; }
    public decimal PrecioBase { get; set; }

    public ICollection<OrdenServicio> OrdenServicios = [];
}

