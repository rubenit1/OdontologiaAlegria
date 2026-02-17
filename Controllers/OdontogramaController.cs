using DTOs.CatalogoOdontologico;
using DTOs.Odontograma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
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
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> PostCompleto(OdontogramaCompletoCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Extraer usuario_id del claim JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { Mensaje = "Token inválido o usuario no identificado." });

        var (ok, mensaje, codigo) = await _repo.GuardarCompletoAsync(dto, userId);

        if (ok)
            return Ok(new { Mensaje = mensaje });

        if (codigo == StatusCodes.Status404NotFound)
            return NotFound(new { Mensaje = mensaje });

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }

    // PUT /api/odontograma/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Put(int id, OdontogramaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Extraer usuario_id del claim JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { Mensaje = "Token inválido o usuario no identificado." });

        var (ok, mensaje, codigo) = await _repo.ActualizarDienteAsync(id, dto, userId);

        if (ok)
            return NoContent();

        if (codigo == StatusCodes.Status404NotFound)
            return NotFound(new { Mensaje = mensaje });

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

    // POST /api/odontograma/pieza
    [HttpPost("pieza")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> PostPieza(OdontogramaPiezaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { Mensaje = "Token inválido o usuario no identificado." });

        var (ok, mensaje, codigo) = await _repo.GuardarPiezaGranularAsync(dto, userId);

        if (ok)
            return Ok(new { Mensaje = mensaje });

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }
}