using System.Text.Json;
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

        // Lo que guardó el cierre de ese día (si existe), para compararlo con la caja en vivo
        var cierre = await conn.QueryFirstOrDefaultAsync<CierreFila>(@"
            SELECT id, fecha, total_general, cantidad_pagos, efectivo_esperado,
                   efectivo_contado, diferencia, EfectivoRecibido
            FROM cierre_caja WHERE fecha = @dia", new { dia });
        resumen.YaCerrado = cierre is not null;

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

        if (cierre is not null)
        {
            resumen.CierreId               = cierre.Id;
            resumen.CierreTotalGeneral     = cierre.TotalGeneral;
            resumen.CierreCantidadPagos    = cierre.CantidadPagos;
            resumen.CierreEfectivoEsperado = cierre.EfectivoEsperado;
            resumen.CierreEfectivoContado  = cierre.EfectivoContado;
            resumen.CierreDiferencia       = cierre.Diferencia;
            resumen.CambioTrasCierre       = CajaCambio(cierre, resumen);
            resumen.CierreAnteriorAV5      = cierre.EfectivoRecibido is null;
            resumen.PuedeVolverACerrar     = resumen.CambioTrasCierre && !resumen.CierreAnteriorAV5;
        }

        return resumen;
    }

    // Regla única del aviso: solo cobros (total o cantidad de pagos confirmados).
    // La misma regla está en SQL en SelectCierre (columna Desactualizado).
    private static bool CajaCambio(CierreFila cierre, ResumenDiaDto vivo)
        => vivo.TotalGeneral != cierre.TotalGeneral || vivo.CantidadPagos != cierre.CantidadPagos;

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

    // Listado y detalle comparten la consulta. Desactualizado se calcula aquí mismo,
    // sin llamar a Honorarios: pagos confirmados del día de Guatemala (06:00 UTC a
    // 06:00 UTC del día siguiente, el mismo corte de HoraClinica.RangoDiaUtc) contra
    // lo guardado. Con ISNULL, un día cuyos pagos se anularon todos también se marca.
    private const string SelectCierre = @"
            SELECT
                cc.id, cc.fecha, cc.total_general, cc.cantidad_pagos,
                cc.efectivo_esperado, cc.efectivo_contado, cc.diferencia,
                cc.observaciones, u.nombre_usuario AS usuario_nombre, cc.fecha_cierre,
                cc.EfectivoRecibido, cc.PagadoDoctores, cc.PagadoAjustes,
                CAST(CASE WHEN ISNULL(v.Total, 0) <> cc.total_general
                            OR ISNULL(v.Cantidad, 0) <> cc.cantidad_pagos
                          THEN 1 ELSE 0 END AS BIT) AS Desactualizado,
                CAST(CASE WHEN cc.EfectivoRecibido IS NULL THEN 1 ELSE 0 END AS BIT) AS AnteriorAV5,
                (SELECT COUNT(*) FROM dbo.CierreCajaHistorial h WHERE h.CierreId = cc.id) AS VecesReemplazado
            FROM cierre_caja cc
            INNER JOIN usuario u ON cc.usuario_id = u.id
            OUTER APPLY (SELECT SUM(pg.monto) AS Total, COUNT(*) AS Cantidad
                         FROM pago pg
                         WHERE pg.estado_pago_id = @confirmado
                           AND pg.fecha_pago >= DATEADD(HOUR, 6,  CAST(cc.fecha AS DATETIME))
                           AND pg.fecha_pago <  DATEADD(HOUR, 30, CAST(cc.fecha AS DATETIME))) v
";

    public async Task<IEnumerable<CierreCajaDto>> ListarAsync()
    {
        using var conn = new SqlConnection(_cs);
        var lista = (await conn.QueryAsync<CierreCajaDto>(
            SelectCierre + " ORDER BY cc.fecha DESC",
            new { confirmado = EstadoPagoConfirmado })).AsList();
        foreach (var c in lista) c.FechaCierre = HoraClinica.ALocal(c.FechaCierre)!.Value;   // GETDATE() = UTC
        return lista;
    }

    public async Task<CierreCajaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var cierre = await conn.QueryFirstOrDefaultAsync<CierreCajaDto>(
            SelectCierre + " WHERE cc.id = @id",
            new { id, confirmado = EstadoPagoConfirmado });

        if (cierre is null) return null;
        cierre.FechaCierre = HoraClinica.ALocal(cierre.FechaCierre)!.Value;   // GETDATE() = UTC

        cierre.Desglose = (await conn.QueryAsync<DesgloseMetodoDto>(@"
            SELECT
                ccd.metodo_pago_id, mp.nombre AS metodo_pago,
                ccd.total, ccd.cantidad
            FROM cierre_caja_detalle ccd
            INNER JOIN metodo_pago mp ON ccd.metodo_pago_id = mp.id
            WHERE ccd.cierre_id = @id
              AND ccd.cantidad > 0   -- al volver a cerrar, un método sin pagos queda en cero (no se borra)
            ORDER BY mp.nombre", new { id })).AsList();

        return cierre;
    }

    // Vuelve a cerrar un día cuya caja cambió después del cierre.
    // El cierre anterior se copia a CierreCajaHistorial y cierre_caja queda con
    // los números del resumen en vivo. Todo en una transacción.
    public async Task<(bool ok, string mensaje, int? codigo, int? id)> VolverACerrarAsync(
        int id, decimal efectivoContado, string motivo, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        // 0. Bloquear la fila. Una segunda petición simultánea espera aquí; al
        //    entrar ve el cierre ya actualizado y responde 409.
        var actual = await conn.QueryFirstOrDefaultAsync<CierreFila>(@"
            SELECT id, fecha, total_general, cantidad_pagos, efectivo_esperado,
                   efectivo_contado, diferencia, observaciones, usuario_id, fecha_cierre,
                   EfectivoRecibido, PagadoDoctores, PagadoAjustes
            FROM cierre_caja WITH (UPDLOCK, HOLDLOCK)
            WHERE id = @id", new { id }, tx);

        if (actual is null)
            return (false, "Cierre de caja no encontrado.", 404, null);
        if (actual.EfectivoRecibido is null)
            return (false, "Este cierre es anterior al cálculo actual del efectivo y no se puede volver a cerrar.", 409, null);

        // Resumen en vivo: abre sus propias conexiones (solo lee). Va ANTES de
        // cualquier escritura; desde el primer INSERT hasta el Commit no se llama
        // a ningún método que abra otra conexión (esperaría a esta transacción).
        var vivo = await ResumenDiaAsync(actual.Fecha);
        if (!CajaCambio(actual, vivo))
            return (false, "La caja de ese día no cambió desde el cierre.", 409, null);

        // 1. Foto del cierre actual al historial, con su desglose (sin filas en cero)
        var desglose = (await conn.QueryAsync<DesgloseMetodoDto>(@"
            SELECT ccd.metodo_pago_id, mp.nombre AS metodo_pago, ccd.total, ccd.cantidad
            FROM cierre_caja_detalle ccd
            INNER JOIN metodo_pago mp ON ccd.metodo_pago_id = mp.id
            WHERE ccd.cierre_id = @id AND ccd.cantidad > 0
            ORDER BY mp.nombre", new { id }, tx)).AsList();

        await conn.ExecuteAsync(@"
            INSERT INTO dbo.CierreCajaHistorial
                (CierreId, TotalGeneral, CantidadPagos, EfectivoRecibido, PagadoDoctores,
                 PagadoAjustes, EfectivoEsperado, EfectivoContado, Diferencia, Observaciones,
                 UsuarioId, FechaCierre, DesgloseJson, ReemplazadoPorId, Motivo)
            VALUES
                (@Id, @TotalGeneral, @CantidadPagos, @EfectivoRecibido, @PagadoDoctores,
                 @PagadoAjustes, @EfectivoEsperado, @EfectivoContado, @Diferencia, @Observaciones,
                 @UsuarioId, @FechaCierre, @DesgloseJson, @ReemplazadoPorId, @Motivo)",
            new
            {
                actual.Id, actual.TotalGeneral, actual.CantidadPagos, actual.EfectivoRecibido,
                actual.PagadoDoctores, actual.PagadoAjustes, actual.EfectivoEsperado,
                actual.EfectivoContado, actual.Diferencia, actual.Observaciones,
                actual.UsuarioId, actual.FechaCierre,
                DesgloseJson = JsonSerializer.Serialize(desglose, JsonCamel),
                ReemplazadoPorId = usuarioId,
                Motivo = motivo
            }, tx);

        // 2. El cierre queda con los números de hoy (fórmula vigente)
        await conn.ExecuteAsync(@"
            UPDATE cierre_caja SET
                total_general     = @TotalGeneral,
                cantidad_pagos    = @CantidadPagos,
                efectivo_esperado = @EfectivoEsperado,
                efectivo_contado  = @EfectivoContado,
                diferencia        = @Diferencia,
                observaciones     = @Motivo,
                usuario_id        = @UsuarioId,
                fecha_cierre      = GETDATE(),
                EfectivoRecibido  = @EfectivoRecibido,
                PagadoDoctores    = @PagadoDoctores,
                PagadoAjustes     = @PagadoAjustes
            WHERE id = @id",
            new
            {
                id,
                vivo.TotalGeneral, vivo.CantidadPagos, vivo.EfectivoEsperado,
                EfectivoContado = efectivoContado,
                Diferencia = efectivoContado - vivo.EfectivoEsperado,
                Motivo = motivo,
                UsuarioId = usuarioId,
                vivo.EfectivoRecibido, vivo.PagadoDoctores, vivo.PagadoAjustes
            }, tx);

        // 3. Detalle por método: actualizar los que existen, insertar los nuevos y
        //    dejar en cero los que ya no tienen pagos. Nunca se borra.
        foreach (var d in vivo.Desglose)
        {
            var filas = await conn.ExecuteAsync(@"
                UPDATE cierre_caja_detalle SET total = @Total, cantidad = @Cantidad
                WHERE cierre_id = @id AND metodo_pago_id = @MetodoPagoId",
                new { id, d.MetodoPagoId, d.Total, d.Cantidad }, tx);
            if (filas == 0)
                await conn.ExecuteAsync(@"
                    INSERT INTO cierre_caja_detalle (cierre_id, metodo_pago_id, total, cantidad)
                    VALUES (@id, @MetodoPagoId, @Total, @Cantidad)",
                    new { id, d.MetodoPagoId, d.Total, d.Cantidad }, tx);
        }
        await conn.ExecuteAsync(@"
            UPDATE cierre_caja_detalle SET total = 0, cantidad = 0
            WHERE cierre_id = @id AND metodo_pago_id NOT IN @vigentes",
            new { id, vigentes = vivo.Desglose.Select(d => d.MetodoPagoId).DefaultIfEmpty(0).ToArray() }, tx);

        tx.Commit();
        return (true, "El cierre de caja se guardó de nuevo.", 200, id);
    }

    // Cierres reemplazados de ese día, del más nuevo al más viejo.
    // Devuelve null si el cierre no existe.
    public async Task<List<CierreCajaHistorialDto>?> HistorialAsync(int cierreId)
    {
        using var conn = new SqlConnection(_cs);
        var existe = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM cierre_caja WHERE id = @cierreId", new { cierreId });
        if (existe == 0) return null;

        var filas = await conn.QueryAsync<HistorialFila>(@"
            SELECT h.Id, h.CierreId, h.TotalGeneral, h.CantidadPagos, h.EfectivoRecibido,
                   h.PagadoDoctores, h.PagadoAjustes, h.EfectivoEsperado, h.EfectivoContado,
                   h.Diferencia, h.Observaciones, uc.nombre_usuario AS UsuarioNombre,
                   h.FechaCierre, ur.nombre_usuario AS ReemplazadoPorNombre,
                   h.FechaReemplazo, h.Motivo, h.DesgloseJson
            FROM dbo.CierreCajaHistorial h
            INNER JOIN usuario uc ON uc.id = h.UsuarioId
            INNER JOIN usuario ur ON ur.id = h.ReemplazadoPorId
            WHERE h.CierreId = @cierreId
            ORDER BY h.FechaReemplazo DESC, h.Id DESC", new { cierreId });

        var lista = new List<CierreCajaHistorialDto>();
        foreach (var f in filas)
        {
            // Las dos fechas se guardan con GETDATE() (UTC): se muestran en hora de Guatemala
            f.FechaCierre    = HoraClinica.ALocal(f.FechaCierre)!.Value;
            f.FechaReemplazo = HoraClinica.ALocal(f.FechaReemplazo)!.Value;
            if (!string.IsNullOrWhiteSpace(f.DesgloseJson))
                f.Desglose = JsonSerializer.Deserialize<List<DesgloseMetodoDto>>(f.DesgloseJson, JsonCamel) ?? new();
            lista.Add(f);
        }
        return lista;
    }

    private static readonly JsonSerializerOptions JsonCamel = new(JsonSerializerDefaults.Web);

    // Fila de cierre_caja tal como está guardada
    private sealed class CierreFila
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal TotalGeneral { get; set; }
        public int CantidadPagos { get; set; }
        public decimal EfectivoEsperado { get; set; }
        public decimal EfectivoContado { get; set; }
        public decimal Diferencia { get; set; }
        public string? Observaciones { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaCierre { get; set; }
        public decimal? EfectivoRecibido { get; set; }
        public decimal? PagadoDoctores { get; set; }
        public decimal? PagadoAjustes { get; set; }
    }

    private sealed class HistorialFila : CierreCajaHistorialDto
    {
        public string? DesgloseJson { get; set; }
    }
}
