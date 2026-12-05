using API.Helpers;
using Dapper;
using DTOs.EstadoCuenta;
using Microsoft.Data.SqlClient;

public class EstadoCuentaRepo
{
    private readonly string _cs;

    // Estatus de plan que representan deuda real: 3=Aprobado, 5=Finalizado
    private static readonly int[] EstatusFacturables = { 3, 5 };
    private const int EstadoPagoConfirmado = 1;

    public EstadoCuentaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<EstadoCuentaDto?> ObtenerAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);

        var nombre = await conn.QueryFirstOrDefaultAsync<string>(
            "SELECT nombre + ' ' + apellido FROM paciente WHERE id = @pacienteId",
            new { pacienteId });

        if (nombre is null) return null;

        var dto = new EstadoCuentaDto { PacienteId = pacienteId, PacienteNombre = nombre };

        // Planes facturables (aprobados/finalizados, activos)
        dto.Planes = (await conn.QueryAsync<PlanCuentaDto>(@"
            SELECT
                pt.id                 AS plan_id,
                pt.nombre_plan,
                pt.fecha_creacion,
                ce.nombre             AS estatus,
                pt.total_final,
                ISNULL((
                    SELECT SUM(pg.monto) FROM pago pg
                    WHERE pg.plan_id = pt.id AND pg.estado_pago_id = @confirmado
                ), 0)                 AS pagado
            FROM plan_tratamiento pt
            INNER JOIN cat_estatus_plan ce ON pt.estatus_plan_id = ce.id
            WHERE pt.paciente_id = @pacienteId
              AND pt.activo = 1
              AND pt.estatus_plan_id IN @estatus
            ORDER BY pt.fecha_creacion DESC",
            new { pacienteId, estatus = EstatusFacturables, confirmado = EstadoPagoConfirmado })).AsList();

        // Historial de pagos del paciente
        dto.Pagos = (await conn.QueryAsync<PagoCuentaDto>(@"
            SELECT
                pg.id              AS pago_id,
                pg.plan_id,
                pt.nombre_plan,
                pg.fecha_pago,
                pg.monto,
                mp.nombre          AS metodo_pago,
                ep.nombre          AS estado,
                pg.referencia_externa,
                ur.nombre_usuario  AS registrado_por,
                ua.nombre_usuario  AS anulado_por,
                pg.FechaAnulacion  AS fecha_anulacion
            FROM pago pg
            INNER JOIN metodo_pago mp ON pg.metodo_pago_id = mp.id
            INNER JOIN estado_pago ep ON pg.estado_pago_id = ep.id
            LEFT  JOIN plan_tratamiento pt ON pg.plan_id = pt.id
            -- P20: quién registró y quién anuló (joins por llave primaria: no duplican filas)
            LEFT  JOIN usuario ur ON ur.id = pg.registrado_por_usuario_id
            LEFT  JOIN usuario ua ON ua.id = pg.AnuladoPorUsuarioId
            WHERE pg.paciente_id = @pacienteId
            ORDER BY pg.fecha_pago DESC, pg.id DESC",
            new { pacienteId })).AsList();
        foreach (var p in dto.Pagos)
        {
            p.FechaPago      = HoraClinica.ALocal(p.FechaPago);        // se guarda en UTC
            p.FechaAnulacion = HoraClinica.ALocal(p.FechaAnulacion);
        }

        dto.TotalFacturado = dto.Planes.Sum(p => p.TotalFinal);
        dto.TotalPagado    = dto.Pagos
            .Where(p => p.Estado == "Confirmado")
            .Sum(p => p.Monto);

        return dto;
    }

    public async Task<int> RegistrarPagoAsync(RegistrarPagoDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();
        try
        {
            var pagoId = await conn.ExecuteScalarAsync<int>(@"
                INSERT INTO pago
                    (paciente_id, plan_id, metodo_pago_id, estado_pago_id,
                     monto, fecha_pago, referencia_externa, registrado_por_usuario_id, SedeId)
                OUTPUT INSERTED.id
                VALUES
                    (@PacienteId, @PlanId, @MetodoPagoId, @Confirmado,
                     @Monto, GETDATE(), @ReferenciaExterna, @UsuarioId, @SedeId)",
                new
                {
                    dto.PacienteId, dto.PlanId, dto.MetodoPagoId,
                    Confirmado = EstadoPagoConfirmado,
                    dto.Monto, dto.ReferenciaExterna, UsuarioId = usuarioId, dto.SedeId
                }, tx);

            // Aplicar el pago a las líneas del presupuesto (alimenta el reporte de
            // honorarios por doctor) y marcarlas Realizado.
            var aplicaciones = dto.Aplicaciones is { Count: > 0 }
                ? dto.Aplicaciones
                : dto.PlanDetalleId is int detalleId
                    ? new List<AplicacionPagoDto> { new() { PlanDetalleId = detalleId, Monto = dto.Monto } }
                    : new List<AplicacionPagoDto>();

            foreach (var ap in aplicaciones)
            {
                // Solo líneas activas de un presupuesto del mismo paciente
                var insertadas = await conn.ExecuteAsync(@"
                    INSERT INTO pago_aplicacion (pago_id, plan_detalle_id, monto_aplicado)
                    SELECT @pagoId, pd.id, @monto
                    FROM plan_detalle pd
                    INNER JOIN plan_tratamiento pt ON pt.id = pd.plan_tratamiento_id
                    WHERE pd.id = @detalleId AND pd.activo = 1 AND pt.paciente_id = @pacienteId
                      -- no pagar la línea de más
                      AND @monto <= pd.subtotal_final - ISNULL((
                            SELECT SUM(pa.monto_aplicado) FROM pago_aplicacion pa
                            INNER JOIN pago pg ON pg.id = pa.pago_id
                            WHERE pa.plan_detalle_id = pd.id AND pg.estado_pago_id = @confirmado), 0)",
                    new { pagoId, detalleId = ap.PlanDetalleId, monto = ap.Monto, pacienteId = dto.PacienteId, confirmado = EstadoPagoConfirmado }, tx);
                if (insertadas != 1)
                    throw new InvalidOperationException("el tratamiento no es de un presupuesto activo del paciente o el monto supera su saldo");
                await conn.ExecuteAsync(
                    "UPDATE plan_detalle SET estatus_detalle_id = 3 WHERE id = @detalleId",  // 3 = Realizado
                    new { detalleId = ap.PlanDetalleId }, tx);
            }

            tx.Commit();
            return pagoId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // P20: guarda quién anuló y cuándo (UTC). COALESCE conserva al primero si se anula otra vez.
    public async Task<bool> AnularPagoAsync(int pagoId, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var filas = await conn.ExecuteAsync(@"
            UPDATE pago SET estado_pago_id      = 2,
                            AnuladoPorUsuarioId = COALESCE(AnuladoPorUsuarioId, @usuarioId),
                            FechaAnulacion      = COALESCE(FechaAnulacion, GETDATE())
            WHERE id = @pagoId",
            new { pagoId, usuarioId });
        return filas > 0;
    }
}
