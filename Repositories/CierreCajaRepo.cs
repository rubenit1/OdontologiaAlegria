using Dapper;
using DTOs.CierreCaja;
using Microsoft.Data.SqlClient;
using API.Helpers;

public class CierreCajaRepo
{
    private readonly string _cs;

    private const int EstadoPagoConfirmado = 1;
    private const int MetodoEfectivo = 2;   // metodo_pago: 2 = Efectivo

    private readonly HonorariosRepo _honorarios;

    public CierreCajaRepo(IConfiguration cfg, HonorariosRepo honorarios)
    {
        _cs = cfg.GetConnectionString("DefaultConnection")!;
        _honorarios = honorarios;
    }

    // Resumen calculado del día (preview antes de cerrar)
    public async Task<ResumenDiaDto> ResumenDiaAsync(DateTime fecha)
    {
        using var conn = new SqlConnection(_cs);
        var dia    = fecha.Date;
        // fecha_pago está en UTC (GETDATE de Azure SQL): buscar el día de Guatemala
        var (desdeUtc, hastaUtc) = HoraClinica.RangoDiaUtc(dia);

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
              AND pg.fecha_pago >= @desdeUtc
              AND pg.fecha_pago <  @hastaUtc
            GROUP BY mp.id, mp.nombre
            ORDER BY mp.nombre",
            new { desdeUtc, hastaUtc, confirmado = EstadoPagoConfirmado })).AsList();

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
              AND pg.fecha_pago >= @desdeUtc
              AND pg.fecha_pago <  @hastaUtc
            ORDER BY pg.fecha_pago",
            new { desdeUtc, hastaUtc, confirmado = EstadoPagoConfirmado })).AsList();
        foreach (var p in resumen.Pagos) p.FechaPago = HoraClinica.ALocal(p.FechaPago);

        resumen.TotalGeneral     = resumen.Desglose.Sum(d => d.Total);
        resumen.CantidadPagos    = resumen.Desglose.Sum(d => d.Cantidad);
        resumen.EfectivoRecibido = resumen.Desglose
            .Where(d => d.MetodoPagoId == MetodoEfectivo)
            .Sum(d => d.Total);

        // Salidas de caja: líquido de cada doctor y ajustes (laboratorio, envíos)
        // del reporte de honorarios de cada sede. El IVA no sale: se queda en la clínica.
        var sedes = await conn.QueryAsync<int>("SELECT id FROM sede WHERE estado = 1");
        var porDoctor = new Dictionary<int, SalidaDoctorDto>();
        foreach (var sedeId in sedes)
        {
            var rep = await _honorarios.ReporteAsync(sedeId, dia);
            resumen.PagadoAjustes += rep.TotalAjustes;
            foreach (var d in rep.Doctores.Where(d => d.TotalDoctor != 0))
            {
                var key = d.OdontologoId ?? 0;
                if (!porDoctor.TryGetValue(key, out var salida))
                    porDoctor[key] = salida = new SalidaDoctorDto { OdontologoId = d.OdontologoId, OdontologoNombre = d.OdontologoNombre };
                salida.Monto += d.TotalDoctor;
            }
        }
        resumen.SalidasDoctores = porDoctor.Values.OrderBy(s => s.OdontologoNombre).ToList();
        resumen.PagadoDoctores = resumen.SalidasDoctores.Sum(s => s.Monto);
        resumen.EfectivoEsperado = resumen.EfectivoRecibido - resumen.PagadoDoctores - resumen.PagadoAjustes;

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
                 efectivo_contado, diferencia, observaciones, usuario_id,
                 EfectivoRecibido, PagadoDoctores, PagadoAjustes)
            OUTPUT INSERTED.id
            VALUES
                (@Fecha, @TotalGeneral, @CantidadPagos, @EfectivoEsperado,
                 @EfectivoContado, @Diferencia, @Observaciones, @UsuarioId,
                 @EfectivoRecibido, @PagadoDoctores, @PagadoAjustes)",
            new
            {
                Fecha = dto.Fecha.Date,
                resumen.TotalGeneral,
                resumen.CantidadPagos,
                resumen.EfectivoEsperado,
                dto.EfectivoContado,
                Diferencia = diferencia,
                dto.Observaciones,
                UsuarioId = usuarioId,
                resumen.EfectivoRecibido,
                resumen.PagadoDoctores,
                resumen.PagadoAjustes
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
        var lista = (await conn.QueryAsync<CierreCajaDto>(@"
            SELECT
                cc.id, cc.fecha, cc.total_general, cc.cantidad_pagos,
                cc.efectivo_esperado, cc.efectivo_contado, cc.diferencia,
                cc.observaciones, u.nombre_usuario AS usuario_nombre, cc.fecha_cierre,
                cc.EfectivoRecibido, cc.PagadoDoctores, cc.PagadoAjustes
            FROM cierre_caja cc
            INNER JOIN usuario u ON cc.usuario_id = u.id
            ORDER BY cc.fecha DESC")).AsList();
        foreach (var c in lista) c.FechaCierre = HoraClinica.ALocal(c.FechaCierre)!.Value;   // GETDATE() = UTC
        return lista;
    }

    public async Task<CierreCajaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var cierre = await conn.QueryFirstOrDefaultAsync<CierreCajaDto>(@"
            SELECT
                cc.id, cc.fecha, cc.total_general, cc.cantidad_pagos,
                cc.efectivo_esperado, cc.efectivo_contado, cc.diferencia,
                cc.observaciones, u.nombre_usuario AS usuario_nombre, cc.fecha_cierre,
                cc.EfectivoRecibido, cc.PagadoDoctores, cc.PagadoAjustes
            FROM cierre_caja cc
            INNER JOIN usuario u ON cc.usuario_id = u.id
            WHERE cc.id = @id", new { id });

        if (cierre is null) return null;
        cierre.FechaCierre = HoraClinica.ALocal(cierre.FechaCierre)!.Value;   // GETDATE() = UTC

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
