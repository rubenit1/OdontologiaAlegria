using API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Reportes de gerencia (P16). Muestra ingresos y lo que gana cada doctor:
// exige el permiso de menú, no basta con tener sesión.
[ApiController]
[Route("api/gerencia")]
[Authorize]
[RequierePermiso("/inicio/reportes")]
public class GerenciaController : ControllerBase
{
    private readonly GerenciaRepo _repo;

    public GerenciaController(GerenciaRepo repo) => _repo = repo;

    // GET /api/gerencia/ingresos?anio=2026&mes=11
    [HttpGet("ingresos")]
    public async Task<IActionResult> Ingresos([FromQuery] int anio, [FromQuery] int mes)
        => MesValido(anio, mes, out var error) ? Ok(await _repo.IngresosAsync(anio, mes)) : error!;

    // GET /api/gerencia/clinica-doctor?anio=2026&mes=11
    [HttpGet("clinica-doctor")]
    public async Task<IActionResult> ClinicaDoctor([FromQuery] int anio, [FromQuery] int mes)
        => MesValido(anio, mes, out var error) ? Ok(await _repo.ClinicaDoctorAsync(anio, mes)) : error!;

    // GET /api/gerencia/por-cobrar
    [HttpGet("por-cobrar")]
    public async Task<IActionResult> PorCobrar()
        => Ok(await _repo.PorCobrarAsync());

    // GET /api/gerencia/presupuestos?anio=2026&mes=11
    [HttpGet("presupuestos")]
    public async Task<IActionResult> Presupuestos([FromQuery] int anio, [FromQuery] int mes)
        => MesValido(anio, mes, out var error) ? Ok(await _repo.PresupuestosAsync(anio, mes)) : error!;

    private bool MesValido(int anio, int mes, out IActionResult? error)
    {
        var anioMaximo = HoraClinica.HoyLocal().Year + 1;
        error = anio < 2020 || anio > anioMaximo || mes < 1 || mes > 12
            ? BadRequest(new { mensaje = $"mes inválido: el año va de 2020 a {anioMaximo} y el mes de 1 a 12" })
            : null;
        return error is null;
    }
}
