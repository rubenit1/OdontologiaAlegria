using DTOs.Liquidacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Helpers;

[ApiController]
[Route("api/liquidacion")]
[Authorize]
public class LiquidacionController : ControllerBase
{
    private readonly LiquidacionRepo _repo;
    private readonly LiquidacionPdfService _pdf;

    public LiquidacionController(LiquidacionRepo repo, LiquidacionPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        404 => NotFound(new { mensaje }),
        409 => Conflict(new { mensaje }),
        500 => StatusCode(500, new { mensaje }),
        _ => BadRequest(new { mensaje })
    };

    // GET /api/liquidacion/precarga?sedeId=1&fecha=2026-06-24
    [HttpGet("precarga")]
    public async Task<IActionResult> Precarga([FromQuery] int sedeId, [FromQuery] DateTime fecha)
        => Ok(await _repo.PrecargaAsync(sedeId, fecha));

    // GET /api/liquidacion?sedeId=1&fecha=2026-06-24  — cabecera+detalle por sede/fecha
    [HttpGet]
    public async Task<IActionResult> PorSedeFecha([FromQuery] int sedeId, [FromQuery] DateTime fecha)
    {
        var liq = await _repo.ObtenerAsync(null, sedeId, fecha);
        return liq is null ? NotFound() : Ok(liq);
    }

    // GET /api/liquidacion/historial
    [HttpGet("historial")]
    public async Task<IActionResult> Historial() => Ok(await _repo.HistorialAsync());

    // GET /api/liquidacion/paciente/{pacienteId}/pendientes — líneas cobrables del presupuesto
    [HttpGet("paciente/{pacienteId:int}/pendientes")]
    public async Task<IActionResult> Pendientes(int pacienteId)
        => Ok(await _repo.PendientesPacienteAsync(pacienteId));

    // GET /api/liquidacion/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var liq = await _repo.ObtenerAsync(id);
        return liq is null ? NotFound() : Ok(liq);
    }

    // POST /api/liquidacion  — abre (o devuelve) la liquidación de sede+fecha
    [HttpPost]
    public async Task<IActionResult> Abrir([FromBody] AbrirLiquidacionDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var id = await _repo.AbrirAsync(dto.SedeId, dto.Fecha, this.ObtenerUsuarioId());
        var liq = await _repo.ObtenerAsync(id);
        return Ok(liq);
    }

    // POST /api/liquidacion/detalle
    [HttpPost("detalle")]
    public async Task<IActionResult> AgregarDetalle([FromBody] LiquidacionDetalleSaveDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (ok, mensaje, codigo) = await _repo.AgregarDetalleAsync(dto, this.ObtenerUsuarioId());
        if (!ok) return ToHttp(codigo, mensaje);
        var liq = await _repo.ObtenerAsync(dto.LiquidacionId);
        return Ok(liq);
    }

    // PUT /api/liquidacion/detalle/{id}
    [HttpPut("detalle/{id:int}")]
    public async Task<IActionResult> ActualizarDetalle(int id, [FromBody] LiquidacionDetalleSaveDto dto)
    {
        var (ok, mensaje, codigo) = await _repo.ActualizarDetalleAsync(id, dto, this.ObtenerUsuarioId());
        if (!ok) return ToHttp(codigo, mensaje);
        var liq = await _repo.ObtenerAsync(dto.LiquidacionId);
        return Ok(liq);
    }

    // DELETE /api/liquidacion/detalle/{id}
    [HttpDelete("detalle/{id:int}")]
    public async Task<IActionResult> EliminarDetalle(int id)
    {
        var (ok, mensaje, codigo) = await _repo.EliminarDetalleAsync(id);
        return ok ? NoContent() : ToHttp(codigo, mensaje);
    }

    // PUT /api/liquidacion/{id}/cerrar
    [HttpPut("{id:int}/cerrar")]
    public async Task<IActionResult> Cerrar(int id, [FromBody] CerrarLiquidacionDto dto)
    {
        var (ok, mensaje, codigo) = await _repo.CerrarAsync(id, dto);
        if (!ok) return ToHttp(codigo, mensaje);
        return Ok(new { mensaje });
    }

    // GET /api/liquidacion/{id}/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var liq = await _repo.ObtenerAsync(id);
        if (liq is null) return NotFound();
        var bytes = _pdf.Generar(liq);
        return File(bytes, "application/pdf", $"liquidacion-{liq.Fecha:yyyy-MM-dd}.pdf");
    }
}
