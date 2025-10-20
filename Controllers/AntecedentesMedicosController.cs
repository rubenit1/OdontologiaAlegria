using DTOs.Antecedentes_Medicos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/antecedentes-medicos")]
public class AntecedentesMedicosController : ControllerBase
{
    private readonly IAntecedenteMedicoRepo _repo;

    public AntecedentesMedicosController(IAntecedenteMedicoRepo repo)
    { _repo = repo; }

    // Obtener por paciente
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> GetByPaciente(int pacienteId)
        => Ok(await _repo.GetByPacienteAsync(pacienteId));

    // Obtener por id
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _repo.GetByIdAsync(id));

    // Crear
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AntecedenteMedicoRequest body)
    {
        var usuario = "api"; // o User.Identity.Name si usas JWT
        var id = await _repo.CreateAsync(body, usuario);
        return Ok(new { id });
    }

    // Actualizar
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AntecedenteMedicoRequest body)
    {
        var usuario = "api";
        await _repo.UpdateAsync(id, body, usuario);
        return Ok(new { ok = true });
    }

    // Desactivar (soft-delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var usuario = "api";
        await _repo.DeleteAsync(id, usuario);
        return Ok(new { ok = true });
    }
}
