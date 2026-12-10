using Lavanderia.Modules.Servicios.Dtos;
using Lavanderia.Modules.Servicios.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lavanderia.Modules.Servicios.Controllers;

[ApiController]
[Route("/api/servicios")]
public class ServicioController(ServicioService servicioService) : ControllerBase {
    private readonly ServicioService _servicioService = servicioService;

    [HttpGet]
    public IActionResult ObtenerTodos() {
        return Ok(_servicioService.ObtenerTodos());
    }

    // http://localhost:3000/api/servicios/uuid-uuid-uuid-uuid-uuid
    [HttpGet("{uuid}")]
    public IActionResult ObtenerPorUuid(Guid uuid) {
        var servicio = _servicioService.ObtenerPorUuid(uuid);

        if (servicio is null) {
            return NotFound(new { Message = "Servicio no encontrado" });
        }

        return Ok(servicio);
    }

    [HttpPost]
    public IActionResult Crear(ServicioCreateDto servicioDto) {
        var creado = _servicioService.Crear(servicioDto);
        return Created($"/api/servicios/{creado.Uuid}", creado);
    }

    [HttpDelete("{uuid}")]
    public IActionResult Eliminar(Guid uuid) {
        var eliminado = _servicioService.Eliminar(uuid);

        if (!eliminado) {
            return NotFound(new { Message = "El servicio no se pudo eliminar." });
        }

        return Ok();
    }

    [HttpPatch("{uuid}")]
    public IActionResult ActualizarParcial(Guid uuid, ServicioPatchDto patchDto) {
        if (patchDto.Nombre is null &&
            patchDto.Descripcion is null &&
            patchDto.PrecioBase is null) {
            return BadRequest(new { Message = "Debe enviar al menos un campo válido para actualizar." });
        }

        var actualizado = _servicioService.ActualizarParcial(
            uuid,
            patchDto.Nombre,
            patchDto.Descripcion,
            patchDto.PrecioBase
        );

        if (!actualizado) {
            return NotFound(new { Message = "El servicio no se pudo actualizar." });
        }

        return Ok();
    }
}