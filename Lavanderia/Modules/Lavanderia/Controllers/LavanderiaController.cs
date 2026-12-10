using Lavanderia.Modules.Lavanderia.Dtos;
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
        try {
            var creada = _ordenLavanderiaService.Crear(ordenDto);
            return Created($"/api/lavanderia/{creada.Uuid}", creada);
        }
        catch (Exception ex) {
            return BadRequest(new { Message = ex.Message });
        }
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
        if (actualizarDto.NombreCliente is null &&
            actualizarDto.TipoServicio is null &&
            actualizarDto.PesoKg is null &&
            actualizarDto.PrecioTotal is null) {
            return BadRequest(new { Message = "Debe enviar al menos un campo válido para actualizar." });
        }

        var actualizada = _ordenLavanderiaService.ActualizarParcial(
            uuid,
            actualizarDto.NombreCliente,
            actualizarDto.TipoServicio,
            actualizarDto.PesoKg,
            actualizarDto.PrecioTotal
        );

        if (!actualizada) {
            return NotFound(new { Message = "La orden de lavandería no se pudo actualizar." });
        }

        return Ok();
    }
}