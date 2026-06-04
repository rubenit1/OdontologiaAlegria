using DTOs.Consentimiento;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsentimientoController : ControllerBase
{
    private readonly ConsentimientoRepo _repo;
    private readonly ConsentimientoPdfService _pdf;

    public ConsentimientoController(ConsentimientoRepo repo, ConsentimientoPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    // GET /api/consentimiento/tipos
    [HttpGet("tipos")]
    public async Task<IActionResult> ListarTipos()
        => Ok(await _repo.ListarTiposAsync());

    // GET /api/consentimiento/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> ListarPorPaciente(int pacienteId)
        => Ok(await _repo.ListarPorPacienteAsync(pacienteId));

    // GET /api/consentimiento/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var c = await _repo.ObtenerAsync(id);
        return c is null ? NotFound() : Ok(c);
    }

    // POST /api/consentimiento
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ConsentimientoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirmaBase64))
            return BadRequest(new { mensaje = "La firma digital es obligatoria." });

        var id = await _repo.CrearAsync(dto);
        return CreatedAtAction(nameof(Obtener), new { id }, new { id, mensaje = "Consentimiento guardado correctamente." });
    }

    // GET /api/consentimiento/{id}/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var c = await _repo.ObtenerAsync(id);
        if (c is null) return NotFound();

        // ObtenerAsync retorna texto_legal en el mismo dto a través del campo TipoNombre
        // Necesitamos el texto completo: re-fetch desde tipos
        var tipo = (await _repo.ListarTiposAsync()).FirstOrDefault(t => t.Id == c.TipoId);
        var textoLegal = tipo?.TextoLegal ?? "";

        var bytes = _pdf.Generar(c, textoLegal);
        return File(bytes, "application/pdf", $"consentimiento-{id:D6}.pdf");
    }

    // DELETE /api/consentimiento/{id}  (revocar)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Revocar(int id)
    {
        var c = await _repo.ObtenerAsync(id);
        if (c is null) return NotFound();
        await _repo.RevocarAsync(id);
        return NoContent();
    }
}
