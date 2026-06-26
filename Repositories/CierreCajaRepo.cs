using Dapper;
using DTOs.CierreCaja;
using Microsoft.Data.SqlClient;

public class CierreCajaRepo
{
    private readonly string _cs;

    private const int EstadoPagoConfirmado = 1;
    private const int MetodoEfectivo = 2;   // metodo_pago: 2 = Efectivo

    public CierreCajaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    // Resumen calculado del día (preview antes de cerrar)
    public async Task<ResumenDiaDto> ResumenDiaAsync(DateTime fecha)
    {
        using var conn = new SqlConnection(_cs);
        var dia    = fecha.Date;
        var manana = dia.AddDays(1);

        var resumen = new ResumenDiaDto { Fecha = dia };

        resumen.YaCerrado = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM cierre_caja WHERE fecha = @dia", new { dia }) > 0;

        // Desglose por método (solo pagos Confirmados del día) — rango SARGABLE
        resumen.Desglose = (await conn.QueryAsync<DesgloseMetodoDto>(@"
            SELECT
                mp.id          AS metodo_pago_id,
                mp.nombre      AS metodo_pago,
                SUM(pg.monto)  AS total,
                COUNT(*)       AS cantidad
            FROM pago pg
            INNER JOIN metodo_pago mp ON pg.metodo_pago_id = mp.id
            WHERE pg.estado_pago_id = @confirmado
              AND pg.fecha_pago >= @dia
              AND pg.fecha_pago <  @manana
            GROUP BY mp.id, mp.nombre
            ORDER BY mp.nombre",
            new { dia, manana, confirmado = EstadoPagoConfirmado })).AsList();

        // Lista de pagos del día
        resumen.Pagos = (await conn.QueryAsync<PagoDelDiaDto>(@"
            SELECT
                pg.id                        AS pago_id,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                mp.nombre                    AS metodo_pago,
                pg.monto,
                pg.fecha_pago,
                pg.referencia_externa
            FROM pago pg
            INNER JOIN paciente    p  ON pg.paciente_id    = p.id
            INNER JOIN metodo_pago mp ON pg.metodo_pago_id = mp.id
            WHERE pg.estado_pago_id = @confirmado
              AND pg.fecha_pago >= @dia
              AND pg.fecha_pago <  @manana
            ORDER BY pg.fecha_pago",
            new { dia, manana, confirmado = EstadoPagoConfirmado })).AsList();

        resumen.TotalGeneral     = resumen.Desglose.Sum(d => d.Total);
        resumen.CantidadPagos    = resumen.Desglose.Sum(d => d.Cantidad);
        resumen.EfectivoEsperado = resumen.Desglose
            .Where(d => d.MetodoPagoId == MetodoEfectivo)
            .Sum(d => d.Total);

        return resumen;
    }

    public async Task<int> RegistrarCierreAsync(RegistrarCierreDto dto, int usuarioId)
    {
        var resumen = await ResumenDiaAsync(dto.Fecha);

        using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        var diferencia = dto.EfectivoContado - resumen.EfectivoEsperado;

        var cierreId = await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO cierre_caja
                (fecha, total_general, cantidad_pagos, efectivo_esperado,
                 efectivo_contado, diferencia, observaciones, usuario_id)
            OUTPUT INSERTED.id
            VALUES
                (@Fecha, @TotalGeneral, @CantidadPagos, @EfectivoEsperado,
                 @EfectivoContado, @Diferencia, @Observaciones, @UsuarioId)",
            new
            {
                Fecha = dto.Fecha.Date,
                resumen.TotalGeneral,
                resumen.CantidadPagos,
                resumen.EfectivoEsperado,
                dto.EfectivoContado,
                Diferencia = diferencia,
                dto.Observaciones,
                UsuarioId = usuarioId
            }, tx);

        foreach (var d in resumen.Desglose)
        {
            await conn.ExecuteAsync(@"
                INSERT INTO cierre_caja_detalle (cierre_id, metodo_pago_id, total, cantidad)
                VALUES (@cierreId, @MetodoPagoId, @Total, @Cantidad)",
                new { cierreId, d.MetodoPagoId, d.Total, d.Cantidad }, tx);
        }

        tx.Commit();
        return cierreId;
    }

    public async Task<IEnumerable<CierreCajaDto>> ListarAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CierreCajaDto>(@"
            SELECT
                cc.id, cc.fecha, cc.total_general, cc.cantidad_pagos,
                cc.efectivo_esperado, cc.efectivo_contado, cc.diferencia,
                cc.observaciones, u.nombre_usuario AS usuario_nombre, cc.fecha_cierre
            FROM cierre_caja cc
            INNER JOIN usuario u ON cc.usuario_id = u.id
            ORDER BY cc.fecha DESC");
    }

    public async Task<CierreCajaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var cierre = await conn.QueryFirstOrDefaultAsync<CierreCajaDto>(@"
            SELECT
                cc.id, cc.fecha, cc.total_general, cc.cantidad_pagos,
                cc.efectivo_esperado, cc.efectivo_contado, cc.diferencia,
                cc.observaciones, u.nombre_usuario AS usuario_nombre, cc.fecha_cierre
            FROM cierre_caja cc
            INNER JOIN usuario u ON cc.usuario_id = u.id
            WHERE cc.id = @id", new { id });

        if (cierre is null) return null;

        cierre.Desglose = (await conn.QueryAsync<DesgloseMetodoDto>(@"
            SELECT
                ccd.metodo_pago_id, mp.nombre AS metodo_pago,
                ccd.total, ccd.cantidad
            FROM cierre_caja_detalle ccd
            INNER JOIN metodo_pago mp ON ccd.metodo_pago_id = mp.id
            WHERE ccd.cierre_id = @id
            ORDER BY mp.nombre", new { id })).AsList();

        return cierre;
    }
}
