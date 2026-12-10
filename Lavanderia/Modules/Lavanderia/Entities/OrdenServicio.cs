using Lavanderia.Modules.Servicios.Entities;

namespace Lavanderia.Modules.Lavanderia.Entities;

public class OrdenServicio {
    public int OrdenLavanderiaId { get; set; }
    public int ServicioId { get; set; }
    public OrdenLavanderia OrdenLavanderia { get; set; } = null!;
    public Servicio Servicio { get; set; } = null!;
}