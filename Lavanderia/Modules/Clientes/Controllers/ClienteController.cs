using Lavanderia.Modules.Clientes.Dtos;
using Lavanderia.Modules.Clientes.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lavanderia.Modules.Clientes.Controllers;

[ApiController]
[Route("/api/clientes")]
public class ClienteController(ClienteService clienteService) : ControllerBase {
  private readonly ClienteService _clienteService = clienteService;

  [HttpGet]
  public IActionResult FindAll() {
    return Ok(_clienteService.FindAll());
  }

  [HttpGet("{uuid}")]
  public IActionResult FindOne(Guid uuid) {
    var cliente = _clienteService.FindOne(uuid);

    if (cliente is null) {
      return NotFound(new { Message = "Cliente no encontrado" });
    }

    return Ok(cliente);
  }

  [HttpPost]
  public IActionResult Create(ClienteCreateDto clienteDto) {
    var created = _clienteService.Create(clienteDto);
    return Created($"/api/clientes/{created.Uuid}", created);
  }

  [HttpDelete("{uuid}")]
  public IActionResult Delete(Guid uuid) {
    var deleted = _clienteService.Delete(uuid);

    if (!deleted) {
      return NotFound(new { Message = "El cliente no se pudo eliminar." });
    }

    return Ok();
  }

  [HttpPatch("{uuid}")]
  public IActionResult Patch(Guid uuid, ClientePatchDto patchClienteDto) {
    var updated = _clienteService.Patch(
      uuid,
      patchClienteDto.Nombre,
      patchClienteDto.Telefono,
      patchClienteDto.Direccion
    );

    if (!updated) {
      return NotFound(new { Message = "El cliente no se pudo actualizar." });
    }

    return Ok();
  }
}