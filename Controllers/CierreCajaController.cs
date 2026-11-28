using DTOs.CierreCaja;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Helpers;

[ApiController]
[Route("api/cierre-caja")]
[Authorize]
public class CierreCajaController : ControllerBase
{
    private readonly CierreCajaRepo _repo;
    private readonly CierreCajaPdfService _pdf;

    public CierreCajaController(CierreCajaRepo repo, CierreCajaPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    // GET /api/cierre-caja/resumen?fecha=2026-06-06 (default: hoy)
    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen([FromQuery] DateTime? fecha)
        => Ok(await _repo.ResumenDiaAsync(fecha ?? DateTime.Today));

    // POST /api/cierre-caja
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCierreDto dto)
    {
        try
        {
            var id = await _repo.RegistrarCierreAsync(dto, this.ObtenerUsuarioId());
            return Ok(new { id, mensaje = "Cierre de caja registrado." });
        }
        catch (Exception ex) when (ex.Message.Contains("UQ_cierre_caja_fecha"))
        {
            return Conflict(new { mensaje = "Ya existe un cierre de caja para esa fecha." });
        }
    }

    // GET /api/cierre-caja  — historial
    [HttpGet]
    public async Task<IActionResult> Listar()
        => Ok(await _repo.ListarAsync());

    // GET /api/cierre-caja/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var cierre = await _repo.ObtenerAsync(id);
        return cierre is null ? NotFound() : Ok(cierre);
    }

    // GET /api/cierre-caja/{id}/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var cierre = await _repo.ObtenerAsync(id);
        if (cierre is null) return NotFound();

        var bytes = _pdf.Generar(cierre);
        return File(bytes, "application/pdf", $"cierre-caja-{cierre.Fecha:yyyy-MM-dd}.pdf");
    }

    // POST /api/cierre-caja/{id}/volver-a-cerrar
    // La caja de ese día cambió después del cierre: se guarda el cierre con los
    // números de hoy y el anterior queda en el historial. Toca dinero: exige el
    // permiso de la pantalla, no basta la sesión.
    [RequierePermiso("/inicio/cierre-caja")]
    [HttpPost("{id:int}/volver-a-cerrar")]
    public async Task<IActionResult> VolverACerrar(int id, [FromBody] VolverACerrarDto dto)
    {
        var motivo = dto.Motivo?.Trim();
        if (string.IsNullOrEmpty(motivo))
            return BadRequest(new { mensaje = "escribe el motivo para volver a cerrar" });
        if (motivo.Length > 500)
            return BadRequest(new { mensaje = "el motivo no puede pasar de 500 caracteres" });

        var r = await _repo.VolverACerrarAsync(id, dto.EfectivoContado!.Value, motivo, this.ObtenerUsuarioId());
        if (!r.ok) return StatusCode(r.codigo ?? 400, new { mensaje = r.mensaje });
        return Ok(new { id = r.id, mensaje = r.mensaje });
    }

    // GET /api/cierre-caja/{id}/historial — cierres reemplazados de ese día
    [RequierePermiso("/inicio/cierre-caja")]
    [HttpGet("{id:int}/historial")]
    public async Task<IActionResult> Historial(int id)
    {
        var historial = await _repo.HistorialAsync(id);
        return historial is null
            ? NotFound(new { mensaje = "Cierre de caja no encontrado." })
            : Ok(historial);
    }
}
