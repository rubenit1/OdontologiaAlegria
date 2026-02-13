using DTOs.Historia_Odontologica;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/historia-odontologica")]
[Authorize]
public class HistoriaOdontologicaPacienteController : ControllerBase
{
    private readonly IHistoriaOdontologicaRepo _repo;

    public HistoriaOdontologicaPacienteController(IHistoriaOdontologicaRepo repo)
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
    public async Task<IActionResult> Create([FromBody] HistoriaOdontologicaRequest body)
    {
        var usuario = User.Identity?.Name ?? "sistema";
        var id = await _repo.CreateAsync(body, usuario);
        return Ok(new { id });
    }

    // UPDATE: actualizar historia de un paciente
    [HttpPut("paciente/{pacienteId:int}")]
    public async Task<IActionResult> Update(int pacienteId, [FromBody] HistoriaOdontologicaRequest body)
    {
        var usuario = User.Identity?.Name ?? "sistema";
        
        // Buscamos el registro actual para obtener su ID interno
        var current = await _repo.GetByPacienteAsync(pacienteId);
        if (current == null)
            return NotFound(new { mensaje = "No existe una historia para este paciente." });

        body.pacienteId = pacienteId;
        await _repo.UpdateAsync(current.id, body, usuario);
        
        return Ok(new { ok = true });
    }
}
