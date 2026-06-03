using DTOs.Receta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecetaController : ControllerBase
{
    private readonly RecetaRepo _repo;
    private readonly RecetaPdfService _pdf;

    public RecetaController(RecetaRepo repo, RecetaPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    // POST /api/receta
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] RecetaCreateDto dto)
    {
        if (dto.Items.Count == 0)
            return BadRequest(new { mensaje = "La receta debe tener al menos un medicamento." });

        var id = await _repo.CrearAsync(dto);
        return CreatedAtAction(nameof(Obtener), new { id }, new { id, mensaje = "Receta creada correctamente." });
    }

    // GET /api/receta/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        return receta is null ? NotFound() : Ok(receta);
    }

    // GET /api/receta/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> ListarPorPaciente(int pacienteId)
        => Ok(await _repo.ListarPorPacienteAsync(pacienteId));

    // GET /api/receta/{id}/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        if (receta is null) return NotFound();

        var bytes = _pdf.Generar(receta);
        return File(bytes, "application/pdf", $"receta-{id:D4}.pdf");
    }

    // DELETE /api/receta/{id}  (soft delete — anula)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Anular(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        if (receta is null) return NotFound();
        await _repo.AnularAsync(id);
        return NoContent();
    }
}
