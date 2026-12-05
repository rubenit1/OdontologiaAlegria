using DTOs.EstadoCuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Helpers;

[ApiController]
[Route("api/estado-cuenta")]
[Authorize]
public class EstadoCuentaController : ControllerBase
{
    private readonly EstadoCuentaRepo _repo;
    private readonly EstadoCuentaPdfService _pdf;

    public EstadoCuentaController(EstadoCuentaRepo repo, EstadoCuentaPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    // GET /api/estado-cuenta/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> Obtener(int pacienteId)
    {
        var cuenta = await _repo.ObtenerAsync(pacienteId);
        return cuenta is null ? NotFound(new { mensaje = "Paciente no encontrado." }) : Ok(cuenta);
    }

    // GET /api/estado-cuenta/paciente/{pacienteId}/pdf
    [HttpGet("paciente/{pacienteId:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int pacienteId)
    {
        var cuenta = await _repo.ObtenerAsync(pacienteId);
        if (cuenta is null) return NotFound();

        var bytes = _pdf.Generar(cuenta);
        return File(bytes, "application/pdf", $"estado-cuenta-{pacienteId}.pdf");
    }

    // POST /api/estado-cuenta/pago
    [HttpPost("pago")]
    public async Task<IActionResult> RegistrarPago([FromBody] RegistrarPagoDto dto)
    {
        if (dto.Aplicaciones is { Count: > 0 })
        {
            if (dto.Aplicaciones.Select(a => a.PlanDetalleId).Distinct().Count() != dto.Aplicaciones.Count)
                return BadRequest(new { mensaje = "un tratamiento aparece dos veces en el reparto" });
            if (dto.Aplicaciones.Sum(a => a.Monto) > dto.Monto)
                return BadRequest(new { mensaje = "el reparto entre tratamientos supera el monto del pago" });
        }

        try
        {
            var id = await _repo.RegistrarPagoAsync(dto, this.ObtenerUsuarioId());
            return Ok(new { id, mensaje = "Pago registrado correctamente." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT /api/estado-cuenta/pago/{pagoId}/anular
    [HttpPut("pago/{pagoId:int}/anular")]
    public async Task<IActionResult> AnularPago(int pagoId)
    {
        var ok = await _repo.AnularPagoAsync(pagoId, this.ObtenerUsuarioId());
        return ok ? Ok(new { mensaje = "Pago anulado." }) : NotFound(new { mensaje = "Pago no encontrado." });
    }
}
