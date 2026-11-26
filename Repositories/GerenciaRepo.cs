using System.Data;
using API.Helpers;
using Dapper;
using DTOs.Gerencia;
using Microsoft.Data.SqlClient;

// Reportes de gerencia (P16). Zona de dinero: aquí no hay fórmulas nuevas.
//   · Ingresos: mismo filtro que Cierre de Caja (pagos Confirmados).
//   · Qué le queda a la clínica: suma del reporte de Honorarios de cada (sede, día).
//   · Por cobrar: misma definición que Estado de Cuenta.
public class GerenciaRepo
{
    private readonly string _cs;
    private readonly HonorariosRepo _honorarios;

    public GerenciaRepo(IConfiguration cfg, HonorariosRepo honorarios)
    {
        _cs = cfg.GetConnectionString("DefaultConnection")!;
        _honorarios = honorarios;
    }

    // ───────── 1. Ingresos ─────────
    public async Task<IngresosMesDto> IngresosAsync(int anio, int mes)
    {
        using var conn = new SqlConnection(_cs);
        var dto = new IngresosMesDto { Anio = anio, Mes = mes, MesEnCurso = HoraClinica.MesLocal() == (anio, mes) };

        List<IngresoMesDto> serie;
        using (var grid = await conn.QueryMultipleAsync("dbo.sp_gerencia_ingresos",
                   new { anio, mes }, commandType: CommandType.StoredProcedure))
        {
            serie = (await grid.ReadAsync<IngresoMesDto>()).AsList();
            dto.PorMetodo = (await grid.ReadAsync<IngresoMetodoDto>()).AsList();
            dto.PorSede = (await grid.ReadAsync<IngresoSedeDto>()).AsList();
            dto.PorDia = (await grid.ReadAsync<IngresoDiaDto>()).AsList();
        }

        // Serie siempre de 12 puntos: los meses sin pagos van en 0
        var elegido = new DateTime(anio, mes, 1);
        for (var i = 11; i >= 0; i--)
        {
            var m = elegido.AddMonths(-i);
            dto.Serie.Add(serie.FirstOrDefault(x => x.Anio == m.Year && x.Mes == m.Month)
                          ?? new IngresoMesDto { Anio = m.Year, Mes = m.Month });
        }

        dto.TotalMes = dto.Serie[11].Total;
        dto.CantidadPagos = dto.Serie[11].Cantidad;
        dto.TotalMesAnterior = dto.Serie[10].Total;
        dto.VariacionPorcentaje = dto.TotalMesAnterior == 0
            ? null
            : Math.Round((dto.TotalMes - dto.TotalMesAnterior) / dto.TotalMesAnterior * 100m, 1, MidpointRounding.AwayFromZero);
        dto.DiasConCobros = dto.PorDia.Count;
        dto.PromedioPorDia = dto.DiasConCobros == 0
            ? null
            : Math.Round(dto.TotalMes / dto.DiasConCobros, 2, MidpointRounding.AwayFromZero);

        // "Mes siguiente" son cifras a hoy: solo tienen sentido con el mes en curso
        if (dto.MesEnCurso)
        {
            dto.CitasAgendadasMesSiguiente = await conn.ExecuteScalarAsync<int>("dbo.sp_gerencia_mes_siguiente",
                new { anio, mes }, commandType: CommandType.StoredProcedure);
            dto.SaldoPorCobrar = (await PorCobrarAsync()).TotalSaldo;
        }
        return dto;
    }

    // ───────── 2. Qué le queda a la clínica ─────────
    public async Task<ClinicaDoctorMesDto> ClinicaDoctorAsync(int anio, int mes)
    {
        var dto = new ClinicaDoctorMesDto { Anio = anio, Mes = mes };

        List<(int SedeId, DateTime Dia)> dias;
        using (var conn = new SqlConnection(_cs))
        using (var grid = await conn.QueryMultipleAsync("dbo.sp_gerencia_dias_honorarios",
                   new { anio, mes }, commandType: CommandType.StoredProcedure))
        {
            dias = (await grid.ReadAsync<SedeDiaRaw>()).Select(d => (d.SedeId, d.Dia)).ToList();
            var sinSede = await grid.ReadSingleAsync<SinSedeRaw>();
            dto.CobradoSinSede = sinSede.CobradoSinSede;
            dto.PagosSinSede = sinSede.Cantidad;
        }
        dto.DiasCalculados = dias.Count;

        var doctores = new Dictionary<int, ClinicaDoctorFilaDto>();
        var sinDoctor = new ClinicaDoctorFilaDto { Tipo = "SIN_DOCTOR", Nombre = "Sin doctor asignado" };
        var sinTratamiento = new ClinicaDoctorFilaDto { Tipo = "SIN_TRATAMIENTO", Nombre = "Cobrado sin tratamiento" };

        // En serie, a propósito: es el mismo método que usan Honorarios y Cierre de Caja.
        foreach (var (sedeId, dia) in dias)
        {
            var rep = await _honorarios.ReporteAsync(sedeId, dia);
            dto.TotalCobrado += rep.TotalCobrado;
            dto.TotalAjustes += rep.TotalAjustes;

            foreach (var g in rep.Doctores)
            {
                // El calculador crea dos grupos sin OdontologoId: "Sin doctor asignado" y
                // "Clínica (cobros sin tratamiento)". Se distinguen por el tipo de línea.
                foreach (var l in g.Lineas)
                {
                    ClinicaDoctorFilaDto fila;
                    if (l.Tipo == "SIN_LINEA") fila = sinTratamiento;
                    else if (g.OdontologoId is int id)
                    {
                        if (!doctores.TryGetValue(id, out fila!))
                            doctores[id] = fila = new ClinicaDoctorFilaDto { Tipo = "DOCTOR", OdontologoId = id, Nombre = g.OdontologoNombre };
                    }
                    else fila = sinDoctor;

                    // Las líneas REFERENTE repiten el abono de la original: no se suman a lo cobrado
                    if (l.Tipo is "COBRO" or "SIN_LINEA") fila.Cobrado += l.Abono;
                    fila.HonorarioLiquido += l.MontoDoctor;
                    fila.Clinica += l.MontoClinica;
                    fila.IvaRetenido += l.Iva ?? 0;
                }
            }
        }

        dto.Filas = doctores.Values.OrderBy(f => f.Nombre).ToList();
        if (Tiene(sinDoctor)) dto.Filas.Add(sinDoctor);
        if (Tiene(sinTratamiento)) dto.Filas.Add(sinTratamiento);

        dto.TotalDoctores = dto.Filas.Sum(f => f.HonorarioLiquido);
        dto.TotalClinica = dto.Filas.Sum(f => f.Clinica);
        dto.TotalIvaRetenido = dto.Filas.Sum(f => f.IvaRetenido);
        return dto;

        static bool Tiene(ClinicaDoctorFilaDto f) =>
            f.Cobrado != 0 || f.HonorarioLiquido != 0 || f.Clinica != 0 || f.IvaRetenido != 0;
    }

    // ───────── 3. Por cobrar ─────────
    public async Task<PorCobrarDto> PorCobrarAsync()
    {
        using var conn = new SqlConnection(_cs);
        var filas = (await conn.QueryAsync<PorCobrarRaw>("dbo.sp_gerencia_por_cobrar",
            commandType: CommandType.StoredProcedure)).AsList();

        var hoy = HoraClinica.HoyLocal();
        var dto = new PorCobrarDto();
        foreach (var r in filas)
        {
            // Días de Guatemala desde el último pago o, si nunca pagó, desde su plan más antiguo
            var referencia = HoraClinica.ALocal(r.UltimoPago ?? r.PlanMasAntiguo)?.Date ?? hoy;
            dto.Filas.Add(new PorCobrarFilaDto
            {
                PacienteId = r.PacienteId,
                PacienteNombre = r.PacienteNombre,
                Telefono = r.Telefono,
                Facturado = r.Facturado,
                Pagado = r.Pagado,
                Saldo = r.Saldo,
                UltimoPago = HoraClinica.ALocal(r.UltimoPago),
                DiasSinAbonar = Math.Max(0, (hoy - referencia).Days),
            });
        }

        dto.TotalSaldo = dto.Filas.Sum(f => f.Saldo);
        dto.Pacientes = dto.Filas.Count;
        dto.Tramos = new List<PorCobrarTramoDto>
        {
            Tramo("0 a 30 días", f => f.DiasSinAbonar <= 30),
            Tramo("31 a 60 días", f => f.DiasSinAbonar is > 30 and <= 60),
            Tramo("Más de 60 días", f => f.DiasSinAbonar > 60),
        };
        return dto;

        PorCobrarTramoDto Tramo(string nombre, Func<PorCobrarFilaDto, bool> en)
        {
            var del = dto.Filas.Where(en).ToList();
            return new PorCobrarTramoDto { Tramo = nombre, Pacientes = del.Count, Saldo = del.Sum(f => f.Saldo) };
        }
    }

    // ───────── 4. Presupuestos ─────────
    public async Task<PresupuestosMesDto> PresupuestosAsync(int anio, int mes)
    {
        using var conn = new SqlConnection(_cs);
        var dto = new PresupuestosMesDto { Anio = anio, Mes = mes };

        using (var grid = await conn.QueryMultipleAsync("dbo.sp_gerencia_presupuestos",
                   new { anio, mes }, commandType: CommandType.StoredProcedure))
        {
            dto.PorEstado = (await grid.ReadAsync<PresupuestoEstadoDto>()).AsList();
            dto.AprobadoSinAbonos = (await grid.ReadAsync<AprobadoSinAbonoDto>()).AsList();
        }

        dto.TotalCantidad = dto.PorEstado.Sum(e => e.Cantidad);
        dto.TotalMonto = dto.PorEstado.Sum(e => e.Total);
        dto.TotalCobrado = dto.PorEstado.Sum(e => e.Cobrado);
        dto.TotalAprobadoSinAbonos = dto.AprobadoSinAbonos.Sum(a => a.Monto);

        // Aceptación = (Aprobado + Finalizado) ÷ (Presentado + Aprobado + Rechazado + Finalizado).
        // Borrador (1) y Anulado (6) todavía no son una decisión del paciente.
        int Cant(params int[] ids) => dto.PorEstado.Where(e => ids.Contains(e.EstatusPlanId)).Sum(e => e.Cantidad);
        var decididos = Cant(2, 3, 4, 5);
        dto.AceptacionPorcentaje = decididos == 0
            ? null
            : Math.Round(Cant(3, 5) * 100m / decididos, 1, MidpointRounding.AwayFromZero);
        return dto;
    }

    private sealed class SedeDiaRaw { public int SedeId { get; set; } public DateTime Dia { get; set; } }
    private sealed class SinSedeRaw { public decimal CobradoSinSede { get; set; } public int Cantidad { get; set; } }
    private sealed class PorCobrarRaw
    {
        public int PacienteId { get; set; }
        public string PacienteNombre { get; set; } = "";
        public string? Telefono { get; set; }
        public decimal Facturado { get; set; }
        public decimal Pagado { get; set; }
        public decimal Saldo { get; set; }
        public DateTime? UltimoPago { get; set; }
        public DateTime? PlanMasAntiguo { get; set; }
    }
}
