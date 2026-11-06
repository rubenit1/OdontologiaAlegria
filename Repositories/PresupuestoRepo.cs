using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using DTOs.Presupuesto; // <--- ESTA LÍNEA ES LA CLAVE

namespace Repositories;

public sealed class PresupuestoRepo
{
    private readonly string _cs;
    private const string SP_PLAN = "dbo.sp_crud_plan_tratamiento";
    private const string SP_DETALLE = "dbo.sp_crud_plan_detalle";

    // Helpers
    private sealed class ProcMsg { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } }
    private sealed class CrearFlexible { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } public int? id { get; set; } }
    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm) => pm is null ? (true, "OK", null) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);
    private static (bool ok, string mensaje, int? codigo, int? id) MapCrear(CrearFlexible? cf) => cf is null ? (true, "OK", null, null) : (!(cf.Codigo is >= 400), cf.Mensaje, cf.Codigo, cf.id);

    public PresupuestoRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string error.");

    // ================== CABECERA ==================

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> CrearPresupuestoAsync(PresupuestoCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        // 1. Creamos el objeto anónimo explícito para Dapper
        var parametros = new
        {
            opcion = "C",
            paciente_id = dto.PacienteId,
            usuario_creador_id = dto.UsuarioCreadorId,
            nombre_plan = dto.NombrePlan,
            observaciones = dto.Observaciones
        };

        // 2. Usamos argumentos nombrados (param:) para evitar la confusión
        var pm = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(
            sql: SP_PLAN,
            param: parametros,
            commandType: CommandType.StoredProcedure
        );

        return MapCrear(pm);
    }

    // Lista completa o resumen
    public async Task<IEnumerable<PresupuestoBusquedaDto>> ListarPresupuestosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PresupuestoBusquedaDto>(SP_PLAN, new { opcion = "R" }, commandType: CommandType.StoredProcedure);
    }

    public async Task<PresupuestoDto?> ObtenerPresupuestoAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<PresupuestoDto>(SP_PLAN, new { opcion = "I", id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarPresupuestoAsync(int id, PresupuestoUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var p = new { opcion = "U", id, nombre_plan = dto.NombrePlan, observaciones = dto.Observaciones, estatus_plan_id = dto.EstatusPlanId };
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_PLAN, p, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarPresupuestoAsync(int id, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_PLAN, new { opcion = "D", id, usuario_id = usuarioId }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ================== ITEMS ==================

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> AgregarItemAsync(DetalleCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var p = new
        {
            opcion = "C",
            plan_tratamiento_id = dto.PlanTratamientoId,
            tratamiento_catalogo_id = dto.TratamientoCatalogoId,
            nivel_precio_seleccionado = dto.NivelPrecioSeleccionado,
            cantidad = dto.Cantidad,
            descuento_porcentaje = dto.DescuentoPorcentaje,
            descuento_monto = dto.DescuentoMonto,
            motivo_descuento = dto.MotivoDescuento,
            usuario_autorizo_id = dto.UsuarioAutorizoId,
            medico_asignado_id = dto.MedicoAsignadoId
        };
        var pm = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(SP_DETALLE, p, commandType: CommandType.StoredProcedure);
        return MapCrear(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarItemAsync(int id, DetalleUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var p = new
        {
            opcion = "U",
            id,
            cantidad = dto.Cantidad,
            descuento_porcentaje = dto.DescuentoPorcentaje,
            descuento_monto = dto.DescuentoMonto,
            estatus_detalle_id = dto.EstatusDetalleId,
            usuario_autorizo_id = dto.UsuarioAutorizoId,
            medico_asignado_id = dto.MedicoAsignadoId
        };
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_DETALLE, p, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<IEnumerable<PresupuestoDetalleDto>> ListarItemsAsync(int planId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PresupuestoDetalleDto>(SP_DETALLE, new { opcion = "R", plan_tratamiento_id = planId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> EliminarItemAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_DETALLE, new { opcion = "D", id }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }
}