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
    [RequierePermiso("/inicio/comisiones")]
    [HttpGet("doctores")]
    public async Task<ActionResult<IEnumerable<ComisionDoctorDto>>> Doctores()
        => Ok(await _repo.ListarDoctoresAsync());

    [RequierePermiso("/inicio/comisiones")]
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
    [RequierePermiso("/inicio/comisiones")]
    [HttpGet("tratamientos")]
    public async Task<ActionResult<IEnumerable<ComisionTratamientoDto>>> Tratamientos()
        => Ok(await _repo.ListarTratamientosAsync());

    [RequierePermiso("/inicio/comisiones")]
    [HttpPut("tratamientos/{id:int}")]
    public async Task<ActionResult> GuardarTratamiento(int id, ComisionTratamientoUpdateDto dto)
        => Resultado(await _repo.GuardarTratamientoAsync(id, dto, this.ObtenerUsuarioId()));

    // ---------- Catálogo de ajustes ----------
    // Lectura abierta a usuarios autenticados: el presupuesto la usa para elegir el tipo.
    [HttpGet("ajustes")]
    public async Task<ActionResult<IEnumerable<AjusteComisionDto>>> Ajustes([FromQuery] bool soloActivos = true)
        => Ok(await _repo.ListarAjustesAsync(soloActivos));

    [RequierePermiso("/inicio/comisiones")]
    [HttpPost("ajustes")]
    public async Task<ActionResult> CrearAjuste(AjusteComisionSaveDto dto)
        => Resultado(await _repo.GuardarAjusteAsync(null, dto), creado: true);

    [RequierePermiso("/inicio/comisiones")]
    [HttpPut("ajustes/{id:int}")]
    public async Task<ActionResult> EditarAjuste(int id, AjusteComisionSaveDto dto)
        => Resultado(await _repo.GuardarAjusteAsync(id, dto));

    [RequierePermiso("/inicio/comisiones")]
    [HttpDelete("ajustes/{id:int}")]
    public async Task<ActionResult> DesactivarAjuste(int id)
        => Resultado(await _repo.DesactivarAjusteAsync(id));

    // ---------- Ajustes en el presupuesto del paciente ----------
    [RequierePermiso("/inicio/presupuesto")]
    [HttpGet("presupuesto/{planTratamientoId:int}/ajustes")]
    public async Task<ActionResult<IEnumerable<PlanDetalleAjusteDto>>> AjustesPresupuesto(int planTratamientoId)
        => Ok(await _repo.ListarAjustesPresupuestoAsync(planTratamientoId));

    [RequierePermiso("/inicio/presupuesto")]
    [HttpPost("lineas/{planDetalleId:int}/ajustes")]
    public async Task<ActionResult> AgregarAjusteLinea(int planDetalleId, PlanDetalleAjusteCreateDto dto)
        => Resultado(await _repo.AgregarAjusteLineaAsync(planDetalleId, dto, this.ObtenerUsuarioId()), creado: true);

    [RequierePermiso("/inicio/presupuesto")]
    [HttpDelete("lineas/ajustes/{id:int}")]
    public async Task<ActionResult> AnularAjusteLinea(int id)
        => Resultado(await _repo.AnularAjusteLineaAsync(id));
}
