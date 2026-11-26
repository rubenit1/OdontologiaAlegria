using API.Helpers;
using DTOs.Reportes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[RequierePermiso("/inicio/reportes")]   // antes bastaba con tener sesión (P16)
public class ReportesController : ControllerBase
{
    private readonly ReportesRepo _repo;

    public ReportesController(ReportesRepo repo) => _repo = repo;

    // GET /api/reportes/citas-por-mes
    [HttpGet("citas-por-mes")]
    public async Task<IActionResult> CitasPorMes()
        => Ok(await _repo.CitasPorMesAsync());

    // GET /api/reportes/cancelaciones-odontologo
    [HttpGet("cancelaciones-odontologo")]
    public async Task<IActionResult> CancelacionesOdontologo()
        => Ok(await _repo.CancelacionesPorOdontologoAsync());

    // GET /api/reportes/motivos-frecuentes
    [HttpGet("motivos-frecuentes")]
    public async Task<IActionResult> MotivosFrecuentes()
        => Ok(await _repo.MotivosFrecuentesAsync());

    // GET /api/reportes/pacientes-nuevos
    [HttpGet("pacientes-nuevos")]
    public async Task<IActionResult> PacientesNuevos()
        => Ok(await _repo.PacientesNuevosAsync());
}
