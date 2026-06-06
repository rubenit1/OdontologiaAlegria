using DTOs.NotaEvolucion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotaEvolucionController : ControllerBase
{
    private readonly NotaEvolucionRepo _repo;

    public NotaEvolucionController(NotaEvolucionRepo repo)
        => _repo = repo;

    // POST /api/notaevolucion  (crea o actualiza — upsert por cita_id)
    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] NotaEvolucionCreateDto dto)
    {
        var nota = await _repo.GuardarAsync(dto);
        return Ok(nota);
    }

    // GET /api/notaevolucion/cita/{citaId}
    [HttpGet("cita/{citaId:int}")]
    public async Task<IActionResult> ObtenerPorCita(int citaId)
    {
        var nota = await _repo.ObtenerPorCitaAsync(citaId);
        return nota is null ? NotFound() : Ok(nota);
    }

    // GET /api/notaevolucion/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> ListarPorPaciente(int pacienteId)
        => Ok(await _repo.ListarPorPacienteAsync(pacienteId));
}
