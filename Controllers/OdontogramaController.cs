using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Odontograma;
using DTOs.CatalogoOdontologico;

[ApiController]
[Route("api/odontograma")]
[Authorize]
public sealed class OdontogramaController : ControllerBase
{
    private readonly OdontogramaRepo _repo;

    public OdontogramaController(OdontogramaRepo repo)
    {
        _repo = repo;
    }

    // POST /api/odontograma/completo
    [HttpPost("completo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> PostCompleto(OdontogramaCompletoCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, codigo) = await _repo.GuardarCompletoAsync(dto);

        if (ok)
        {
            return Ok(new { Mensaje = mensaje });
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }

    // PUT /api/odontograma/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Put(int id, OdontogramaUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, codigo) = await _repo.ActualizarDienteAsync(id, dto);

        if (ok)
        {
            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }

    // GET /api/odontograma/reporte/{exploracionId}
    [HttpGet("reporte/{exploracionId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReporteDiagnosticoDto>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<ReporteDiagnosticoDto>>> GetReporte(int exploracionId)
    {
        var reporte = await _repo.GenerarReporteAsync(exploracionId);

        if (reporte is null || !reporte.Any())
        {
            return NotFound($"No se encontró odontograma para la exploración {exploracionId}.");
        }

        return Ok(reporte);
    }

    // POST /api/odontograma/sugerencias
    [HttpPost("sugerencias")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SugerenciaTratamientoDto>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<SugerenciaTratamientoDto>>> PostSugerencias(
        ObtenerSugerenciasRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var sugerencias = await _repo.ObtenerSugerenciasAsync(request);

        return Ok(sugerencias);
    }
}