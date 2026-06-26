using System.Data;
using Dapper;
using DTOs.Liquidacion;
using Microsoft.Data.SqlClient;

public class LiquidacionRepo
{
    private readonly string _cs;
    private readonly LiquidacionCalculator _calc;
    private readonly OdontologoLiquidacionRepo _configRepo;

    public LiquidacionRepo(IConfiguration cfg, LiquidacionCalculator calc, OdontologoLiquidacionRepo configRepo)
    {
        _cs = cfg.GetConnectionString("DefaultConnection")!;
        _calc = calc;
        _configRepo = configRepo;
    }

    // ---- Catálogo de tratamientos con su regla de comisión ----
    public async Task<IEnumerable<TratamientoComisionDto>> TratamientosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<TratamientoComisionDto>(@"
            SELECT id AS Id, nombre AS Nombre, precio AS Precio,
                   BaseHonorario, TipoComision, MontoDoctor, MontoClinica
            FROM dbo.tratamiento_catalogo
            WHERE activo = 1
            ORDER BY nombre");
    }

    private async Task<TratamientoComisionDto?> ObtenerTratamientoAsync(SqlConnection conn, int id)
        => await conn.QueryFirstOrDefaultAsync<TratamientoComisionDto>(@"
            SELECT id AS Id, nombre AS Nombre, precio AS Precio,
                   BaseHonorario, TipoComision, MontoDoctor, MontoClinica
            FROM dbo.tratamiento_catalogo WHERE id = @id", new { id });

    // ---- Precarga del día (citas + config + tratamientos) ----
    public async Task<PrecargaDto> PrecargaAsync(int sedeId, DateTime fecha)
    {
        using var conn = new SqlConnection(_cs);
        var filas = await conn.QueryAsync<PrecargaFilaDto>(
            "dbo.sp_liquidacion_precarga",
            new { sede_id = sedeId, fecha = fecha.Date },
            commandType: CommandType.StoredProcedure);

        return new PrecargaDto
        {
            Filas = filas.AsList(),
            Config = (await _configRepo.ListarAsync()).AsList(),
            Tratamientos = (await TratamientosAsync()).AsList()
        };
    }

    // ---- Cabecera ----
    public async Task<int> AbrirAsync(int sedeId, DateTime fecha, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_crud_liquidacion",
            new { opcion = "C", sede_id = sedeId, fecha = fecha.Date, usuario_id = usuarioId },
            commandType: CommandType.StoredProcedure);
        return pm?.Id ?? 0;
    }

    public async Task<LiquidacionDto?> ObtenerAsync(int? id, int? sedeId = null, DateTime? fecha = null)
    {
        using var conn = new SqlConnection(_cs);
        using var multi = await conn.QueryMultipleAsync(
            "dbo.sp_crud_liquidacion",
            new { opcion = "R", id, sede_id = sedeId, fecha = fecha?.Date },
            commandType: CommandType.StoredProcedure);

        var cab = await multi.ReadFirstOrDefaultAsync<LiquidacionDto>();
        if (cab is null) return null;
        cab.Detalles = (await multi.ReadAsync<LiquidacionDetalleDto>()).AsList();
        return cab;
    }

    public async Task<IEnumerable<LiquidacionDto>> HistorialAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<LiquidacionDto>(@"
            SELECT c.Id, c.SedeId, s.nombre AS SedeNombre, c.Fecha, c.Estado,
                   c.TotalGeneral, c.EfectivoEsperado, c.EfectivoContado, c.Diferencia, c.FechaCierre
            FROM dbo.LiquidacionCaja c
            LEFT JOIN dbo.sede s ON s.id = c.SedeId
            ORDER BY c.Fecha DESC, c.Id DESC");
    }

    public async Task<(bool ok, string mensaje, int? codigo)> CerrarAsync(int id, CerrarLiquidacionDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_crud_liquidacion",
            new { opcion = "U", id, efectivo_contado = dto.EfectivoContado, observaciones = dto.Observaciones },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ---- Pendientes del presupuesto del paciente ----
    public async Task<IEnumerable<PendienteDto>> PendientesPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PendienteDto>(
            "dbo.sp_liquidacion_pendientes_paciente",
            new { paciente_id = pacienteId },
            commandType: CommandType.StoredProcedure);
    }

    // ---- Detalle (calcula montos en servidor) ----
    public async Task<(bool ok, string mensaje, int? codigo)> AgregarDetalleAsync(LiquidacionDetalleSaveDto dto, int usuarioId)
        => await GuardarDetalleAsync("C", null, dto, usuarioId);

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarDetalleAsync(int id, LiquidacionDetalleSaveDto dto, int usuarioId)
        => await GuardarDetalleAsync("U", id, dto, usuarioId);

    private async Task<(bool ok, string mensaje, int? codigo)> GuardarDetalleAsync(string opcion, int? id, LiquidacionDetalleSaveDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);

        TratamientoComisionDto? tx = dto.TratamientoId.HasValue
            ? await ObtenerTratamientoAsync(conn, dto.TratamientoId.Value)
            : null;
        var cfg = await _configRepo.ObtenerConfigAsync(dto.OdontologoId);

        var c = _calc.Calcular(
            dto.Valor, dto.Abono, dto.RequiereFactura, tx, cfg,
            dto.BaseHonorarioOverride, dto.MontoDoctorOverride, dto.MontoClinicaOverride);

        // Integración presupuesto: al crear contra una línea del plan, se genera el pago
        // aplicado a esa línea y se marca Realizado (sincroniza estado de cuenta + presupuesto).
        int? pagoId = null;
        if (opcion == "C" && dto.PlanDetalleId.HasValue)
        {
            var pago = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
                "dbo.sp_liquidacion_aplicar_pago",
                new
                {
                    opcion = "C",
                    plan_detalle_id = dto.PlanDetalleId,
                    plan_id = dto.PlanTratamientoId,
                    paciente_id = dto.PacienteId,
                    metodo_pago_id = dto.MetodoPagoId,
                    abono = dto.Abono,
                    usuario_id = usuarioId
                },
                commandType: CommandType.StoredProcedure);
            if (pago is { Codigo: >= 400 }) return Map(pago);
            pagoId = pago?.PagoId;
        }

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_liquidacion_detalle",
            new
            {
                opcion,
                id,
                liquidacion_id = dto.LiquidacionId,
                odontologo_id = dto.OdontologoId,
                paciente_id = dto.PacienteId,
                paciente_nombre = dto.PacienteNombre,
                tratamiento_id = dto.TratamientoId,
                tratamiento_desc = dto.TratamientoDesc ?? tx?.Nombre,
                valor = dto.Valor,
                abono = dto.Abono,
                metodo_pago_id = dto.MetodoPagoId,
                requiere_factura = dto.RequiereFactura,
                monto_factura = c.MontoFactura,
                base_honorario = c.BaseHonorario,
                monto_doctor = c.MontoDoctor,
                monto_clinica = c.MontoClinica,
                comision_referente = c.ComisionReferente,
                es_manual = dto.EsManual,
                plan_detalle_id = dto.PlanDetalleId,
                pago_id = pagoId
            },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> EliminarDetalleAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        // Si la fila vino del presupuesto, revertir el pago y el estatus de la línea
        var fila = await conn.QueryFirstOrDefaultAsync<(int? PagoId, int? PlanDetalleId)>(
            "SELECT PagoId, PlanDetalleId FROM dbo.LiquidacionDetalle WHERE Id = @id", new { id });
        if (fila.PagoId.HasValue)
        {
            await conn.ExecuteAsync(
                "dbo.sp_liquidacion_aplicar_pago",
                new { opcion = "D", plan_detalle_id = fila.PlanDetalleId, pago_id = fila.PagoId },
                commandType: CommandType.StoredProcedure);
        }

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_liquidacion_detalle",
            new { opcion = "D", id },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? Id { get; set; }
        public int? PagoId { get; set; }
    }

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (false, "Sin respuesta del procedimiento.", 500)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);
}
