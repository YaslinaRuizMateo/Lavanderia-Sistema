using Lavanderia.Modules.Lavanderia.Dtos;
using Lavanderia.Modules.Lavanderia.Entities;
using Lavanderia.Modules.Lavanderia.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lavanderia.Modules.Lavanderia.Controllers;

[ApiController]
[Route("/api/lavanderia")]
public class LavanderiaController(OrdenLavanderiaService ordenLavanderiaService) : ControllerBase {
    private readonly OrdenLavanderiaService _ordenLavanderiaService = ordenLavanderiaService;

    [HttpGet]
    public IActionResult ObtenerTodas() {
        return Ok(_ordenLavanderiaService.ObtenerTodas());
    }

    // http://localhost:3000/api/lavanderia/uuid-uuid-uuid-uuid-uuid
    [HttpGet("{uuid}")]
    public IActionResult ObtenerPorUuid(Guid uuid) {
        var orden = _ordenLavanderiaService.ObtenerPorUuid(uuid);

        if (orden is null) {
            return NotFound(new { Message = "Orden de lavandería no encontrada" });
        }

        return Ok(orden);
    }

    [HttpPost]
    public IActionResult Crear(CrearOrdenLavanderiaDto ordenDto) {
        if (string.IsNullOrWhiteSpace(ordenDto.NombreCliente) || string.IsNullOrWhiteSpace(ordenDto.TipoServicio)) {
            return BadRequest(new { Message = "El nombre del cliente y el tipo de servicio no pueden estar vacíos." });
        }

        var orden = new OrdenLavanderia {
            Uuid = Guid.NewGuid(),
            NombreCliente = ordenDto.NombreCliente,
            TipoServicio = ordenDto.TipoServicio,
            PesoKg = ordenDto.PesoKg,
            PrecioTotal = ordenDto.PrecioTotal
        };

        _ordenLavanderiaService.Crear(orden);

        return Created();
    }

    [HttpDelete("{uuid}")]
    public IActionResult Eliminar(Guid uuid) {
        var eliminada = _ordenLavanderiaService.Eliminar(uuid);

        if (!eliminada) {
            return NotFound(new { Message = "La orden de lavandería no se pudo eliminar." });
        }

        return Ok();
    }

    [HttpPatch("{uuid}")]
    public IActionResult ActualizarParcial(Guid uuid, ActualizarOrdenLavanderiaDto actualizarDto) {
        var nombreCliente = actualizarDto.NombreCliente;
        var tipoServicio = actualizarDto.TipoServicio;
        var pesoKg = actualizarDto.PesoKg;
        var precioTotal = actualizarDto.PrecioTotal;

        var actualizada = _ordenLavanderiaService.ActualizarParcial(uuid, nombreCliente, tipoServicio, pesoKg, precioTotal);

        if (!actualizada) {
            return NotFound(new { Message = "La orden de lavandería no se pudo actualizar." });
        }

        return Ok();
    }
}