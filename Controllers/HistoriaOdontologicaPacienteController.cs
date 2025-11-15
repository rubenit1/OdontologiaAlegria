using DTOs.HistoriaOdontologica;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/historia-odontologica")]
public class HistoriaOdontologicaPacienteController : ControllerBase
{
    private readonly IHistoriaOdontologicaPacienteRepo _repo;

    public HistoriaOdontologicaPacienteController(
        IHistoriaOdontologicaPacienteRepo repo)
    {
        _repo = repo;
    }

    // READ: obtener la historia por paciente
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> GetByPaciente(int pacienteId)
    {
        var data = await _repo.GetByPacienteAsync(pacienteId);
        if (data is null)
            return NotFound();

        return Ok(data);
    }

    // CREATE: crear historia para un paciente
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] HistoriaOdontologicaPacienteRequest body)
    {
        // Opcional: podrías validar que no exista ya una historia para ese paciente
        // y devolver 409 Conflict si ya hay registro.

        var id = await _repo.CreateAsync(body);
        return Ok(new { id });
    }

    // UPDATE: actualizar historia de un paciente
    [HttpPut("paciente/{pacienteId:int}")]
    public async Task<IActionResult> Update(int pacienteId, [FromBody] HistoriaOdontologicaPacienteRequest body)
    {
        // Nos aseguramos de trabajar con el pacienteId de la ruta
        body.pacienteId = pacienteId;

        var rows = await _repo.UpdateAsync(pacienteId, body);
        if (rows == 0)
            return NotFound();

        return Ok(new { ok = true });
    }
}