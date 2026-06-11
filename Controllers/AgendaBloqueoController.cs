using DTOs.AgendaBloqueo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgendaBloqueoController : ControllerBase
{
    private readonly AgendaBloqueoRepo _repo;

    public AgendaBloqueoController(AgendaBloqueoRepo repo)
        => _repo = repo;

    // GET /api/agendabloqueo?odontologoId=&fechaDesde=&fechaHasta=
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int? odontologoId,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta)
        => Ok(await _repo.ListarAsync(odontologoId, fechaDesde, fechaHasta));

    // POST /api/agendabloqueo
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearBloqueoDto dto)
    {
        if (dto.FechaInicio >= dto.FechaFin)
            return BadRequest(new { mensaje = "La fecha de fin debe ser posterior a la fecha de inicio." });

        var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var id = await _repo.CrearAsync(dto, usuarioId);
        return Ok(new { id });
    }

    // DELETE /api/agendabloqueo/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _repo.EliminarAsync(id);
        return NoContent();
    }
}
