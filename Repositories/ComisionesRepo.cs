using System.Data;
using Dapper;
using DTOs.Comisiones;
using Microsoft.Data.SqlClient;

namespace Repositories;

// Configuración de comisiones (doctor, tratamiento, catálogo de ajustes) y
// ajustes registrados contra líneas del presupuesto.
public sealed class ComisionesRepo
{
    private readonly string _cs;

    private sealed class ProcMsg { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } public int? Id { get; set; } }
    private static (bool ok, string mensaje, int? codigo, int? id) Map(ProcMsg? pm)
        => pm is null ? (true, "OK", null, null) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo, pm.Id);

    public ComisionesRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string error.");

    // ---------- Doctores ----------
    public async Task<IEnumerable<ComisionDoctorDto>> ListarDoctoresAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<ComisionDoctorDto>("dbo.sp_crud_odontologo_liquidacion",
            new { opcion = "R" }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> GuardarDoctorAsync(int odontologoId, ComisionDoctorUpdateDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_odontologo_liquidacion", new
        {
            opcion = "U",
            odontologo_id = odontologoId,
            modelo = dto.Modelo,
            porcentaje_doctor = dto.PorcentajeDoctor,
            referente_odontologo_id = dto.Modelo == "REFERENTE" ? dto.ReferenteOdontologoId : null,
            porcentaje_referente = dto.Modelo == "REFERENTE" ? dto.PorcentajeReferente : null,
            usuario_id = usuarioId
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ---------- Tratamientos ----------
    public async Task<IEnumerable<ComisionTratamientoDto>> ListarTratamientosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<ComisionTratamientoDto>("dbo.sp_comision_tratamiento",
            new { opcion = "R" }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> GuardarTratamientoAsync(int id, ComisionTratamientoUpdateDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_comision_tratamiento", new
        {
            opcion = "U",
            id,
            tipo_comision = dto.TipoComision,
            base_honorario = dto.BaseHonorario,
            monto_doctor = dto.MontoDoctor,
            monto_clinica = dto.MontoClinica,
            usuario_id = usuarioId
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ---------- Catálogo de ajustes ----------
    public async Task<IEnumerable<AjusteComisionDto>> ListarAjustesAsync(bool soloActivos)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<AjusteComisionDto>("dbo.sp_crud_ajuste_comision",
            new { opcion = "R", solo_activos = soloActivos }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> GuardarAjusteAsync(int? id, AjusteComisionSaveDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_ajuste_comision", new
        {
            opcion = id is null ? "C" : "U",
            id,
            nombre = dto.Nombre,
            aplicacion = dto.Aplicacion,
            descripcion = dto.Descripcion
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> DesactivarAjusteAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_ajuste_comision",
            new { opcion = "D", id }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ---------- Ajustes en líneas del presupuesto ----------
    public async Task<IEnumerable<PlanDetalleAjusteDto>> ListarAjustesPresupuestoAsync(int planTratamientoId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PlanDetalleAjusteDto>("dbo.sp_crud_plan_detalle_ajuste",
            new { opcion = "R", plan_tratamiento_id = planTratamientoId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> AgregarAjusteLineaAsync(int planDetalleId, PlanDetalleAjusteCreateDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_plan_detalle_ajuste", new
        {
            opcion = "C",
            plan_detalle_id = planDetalleId,
            ajuste_comision_id = dto.AjusteComisionId,
            monto = dto.Monto,
            fecha = dto.Fecha.Date,
            sede_id = dto.SedeId,
            observacion = dto.Observacion,
            usuario_id = usuarioId
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> AnularAjusteLineaAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_plan_detalle_ajuste",
            new { opcion = "D", id }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }
}
