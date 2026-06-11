using DTOs.Recepcion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecepcionController : ControllerBase
{
    private readonly RecepcionRepo _repo;

    public RecepcionController(RecepcionRepo repo)
        => _repo = repo;

    // GET /api/recepcion/hoy — tablero de pacientes del día con sus preferencias
    [HttpGet("hoy")]
    public async Task<IActionResult> CitasDeHoy()
        => Ok(await _repo.CitasDeHoyAsync());

    // PUT /api/recepcion/{citaId}/nota — guardar nota libre de recepción para una cita
    [HttpPut("{citaId:int}/nota")]
    public async Task<IActionResult> ActualizarNota(int citaId, [FromBody] ActualizarNotaRecepcionDto dto)
    {
        await _repo.ActualizarNotaAsync(citaId, dto.NotaRecepcion?.Trim());
        return NoContent();
    }
}
