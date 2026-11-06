using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Comisiones;
using Repositories;
using API.Helpers;

namespace API.Controllers;

// Configuración de comisiones (se usa poco: vive en Administración) y ajustes de
// comisión registrados en las líneas del presupuesto del paciente.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ComisionesController : ControllerBase
{
    private readonly ComisionesRepo _repo;

    public ComisionesController(ComisionesRepo repo) => _repo = repo;

    private ActionResult Resultado((bool ok, string mensaje, int? codigo, int? id) r, bool creado = false)
    {
        if (!r.ok) return StatusCode(r.codigo ?? 400, new { mensaje = r.mensaje });
        return creado ? StatusCode(201, new { id = r.id, mensaje = r.mensaje }) : Ok(new { mensaje = r.mensaje });
    }

    // ---------- % por doctor ----------
    [HttpGet("doctores")]
    public async Task<ActionResult<IEnumerable<ComisionDoctorDto>>> Doctores()
        => Ok(await _repo.ListarDoctoresAsync());

    [HttpPut("doctores/{odontologoId:int}")]
    public async Task<ActionResult> GuardarDoctor(int odontologoId, ComisionDoctorUpdateDto dto)
    {
        if (dto.Modelo == "ESTANDAR" && dto.PorcentajeDoctor is null)
            return BadRequest(new { mensaje = "el % del doctor es obligatorio en el modelo estándar" });
        if (dto.Modelo == "REFERENTE" && (dto.ReferenteOdontologoId is null || dto.PorcentajeReferente is null))
            return BadRequest(new { mensaje = "el referente y su % son obligatorios" });
        if (dto.Modelo == "REFERENTE" && dto.ReferenteOdontologoId == odontologoId)
            return BadRequest(new { mensaje = "un doctor no puede ser su propio referente" });

        return Resultado(await _repo.GuardarDoctorAsync(odontologoId, dto, this.ObtenerUsuarioId()));
    }

    // ---------- Base / monto fijo por tratamiento ----------
    [HttpGet("tratamientos")]
    public async Task<ActionResult<IEnumerable<ComisionTratamientoDto>>> Tratamientos()
        => Ok(await _repo.ListarTratamientosAsync());

    [HttpPut("tratamientos/{id:int}")]
    public async Task<ActionResult> GuardarTratamiento(int id, ComisionTratamientoUpdateDto dto)
        => Resultado(await _repo.GuardarTratamientoAsync(id, dto, this.ObtenerUsuarioId()));

    // ---------- Catálogo de ajustes ----------
    [HttpGet("ajustes")]
    public async Task<ActionResult<IEnumerable<AjusteComisionDto>>> Ajustes([FromQuery] bool soloActivos = true)
        => Ok(await _repo.ListarAjustesAsync(soloActivos));

    [HttpPost("ajustes")]
    public async Task<ActionResult> CrearAjuste(AjusteComisionSaveDto dto)
        => Resultado(await _repo.GuardarAjusteAsync(null, dto), creado: true);

    [HttpPut("ajustes/{id:int}")]
    public async Task<ActionResult> EditarAjuste(int id, AjusteComisionSaveDto dto)
        => Resultado(await _repo.GuardarAjusteAsync(id, dto));

    [HttpDelete("ajustes/{id:int}")]
    public async Task<ActionResult> DesactivarAjuste(int id)
        => Resultado(await _repo.DesactivarAjusteAsync(id));

    // ---------- Ajustes en el presupuesto del paciente ----------
    [HttpGet("presupuesto/{planTratamientoId:int}/ajustes")]
    public async Task<ActionResult<IEnumerable<PlanDetalleAjusteDto>>> AjustesPresupuesto(int planTratamientoId)
        => Ok(await _repo.ListarAjustesPresupuestoAsync(planTratamientoId));

    [HttpPost("lineas/{planDetalleId:int}/ajustes")]
    public async Task<ActionResult> AgregarAjusteLinea(int planDetalleId, PlanDetalleAjusteCreateDto dto)
        => Resultado(await _repo.AgregarAjusteLineaAsync(planDetalleId, dto, this.ObtenerUsuarioId()), creado: true);

    [HttpDelete("lineas/ajustes/{id:int}")]
    public async Task<ActionResult> AnularAjusteLinea(int id)
        => Resultado(await _repo.AnularAjusteLineaAsync(id));
}
