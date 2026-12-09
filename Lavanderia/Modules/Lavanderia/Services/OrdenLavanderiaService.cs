using Lavanderia.Modules.Lavanderia.Entities;
using Lavanderia.Modules.Lavanderia.Repositories;

namespace Lavanderia.Modules.Lavanderia.Services;

public class OrdenLavanderiaService(OrdenLavanderiaRepository ordenLavanderiaRepository) {
    public readonly OrdenLavanderiaRepository _ordenLavanderiaRepository = ordenLavanderiaRepository;

    public List<OrdenLavanderia> ObtenerTodas() {
        return _ordenLavanderiaRepository.ObtenerTodas();
    }

    public void Crear(OrdenLavanderia orden) {
        _ordenLavanderiaRepository.Crear(orden);
    }

    public OrdenLavanderia? ObtenerPorUuid(Guid uuid) {
        return _ordenLavanderiaRepository.ObtenerPorUuid(uuid);
    }

    public bool Eliminar(Guid uuid) {
        return _ordenLavanderiaRepository.Eliminar(uuid);
    }

    public bool ActualizarParcial(Guid uuid, string? nombreCliente, string? tipoServicio, double? pesoKg, decimal? precioTotal) {
        return _ordenLavanderiaRepository.ActualizarParcial(uuid, nombreCliente, tipoServicio, pesoKg, precioTotal);
    }
}