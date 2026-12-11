using Lavanderia.Modules.Servicios.Dtos;
using Lavanderia.Modules.Servicios.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lavanderia.Modules.Servicios.Controllers;

[ApiController]
[Route("/api/servicios")]
public class ServicioController(ServicioService servicioService) : ControllerBase {
  private readonly ServicioService _servicioService = servicioService;

  [HttpGet]
  public IActionResult FindAll() {
    return Ok(_servicioService.FindAll());
  }

  [HttpGet("{uuid}")]
  public IActionResult FindOne(Guid uuid) {
    var servicio = _servicioService.FindOne(uuid);

    if (servicio is null) {
      return NotFound(new { Message = "Servicio no encontrado" });
    }

    return Ok(servicio);
  }

  [HttpPost]
  public IActionResult Create(ServicioCreateDto servicioDto) {
    try {
      var created = _servicioService.Create(servicioDto);
      return Created($"/api/servicios/{created.Uuid}", created);
    }
    catch (Exception ex) {
      return BadRequest(new { Message = ex.Message });
    }
  }

  [HttpDelete("{uuid}")]
  public IActionResult Delete(Guid uuid) {
    var deleted = _servicioService.Delete(uuid);

    if (!deleted) {
      return NotFound(new { Message = "El servicio no se pudo eliminar." });
    }

    return Ok();
  }

  [HttpPatch("{uuid}")]
  public IActionResult Patch(Guid uuid, ServicioPatchDto patchServicioDto) {
    var updated = _servicioService.Patch(
      uuid,
      patchServicioDto.NombreCliente,
      patchServicioDto.Prendas,
      patchServicioDto.Telas,
      patchServicioDto.Cantidad,
      patchServicioDto.TipoServicio,
      patchServicioDto.Estado,
      patchServicioDto.Precio
    );

    if (!updated) {
      return NotFound(new { Message = "El servicio no se pudo actualizar." });
    }

    return Ok();
  }
}