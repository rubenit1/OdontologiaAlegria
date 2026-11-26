namespace DTOs.Gerencia;

// ───────── 1. Ingresos por mes ─────────
public sealed class IngresoMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public decimal Total { get; set; }
    public int Cantidad { get; set; }
}

public sealed class IngresoMetodoDto
{
    public int MetodoPagoId { get; set; }
    public string MetodoPago { get; set; } = "";
    public decimal Total { get; set; }
    public int Cantidad { get; set; }
}

public sealed class IngresoSedeDto
{
    public int? SedeId { get; set; }
    public string Sede { get; set; } = "";
    public decimal Total { get; set; }
    public int Cantidad { get; set; }
}

public sealed class IngresoDiaDto
{
    public DateTime Dia { get; set; }
    public decimal Total { get; set; }
    public int Cantidad { get; set; }
}

public sealed class IngresosMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public bool MesEnCurso { get; set; }              // el mes elegido es el actual de Guatemala: es parcial
    public decimal TotalMes { get; set; }
    public int CantidadPagos { get; set; }
    public decimal TotalMesAnterior { get; set; }
    public decimal? VariacionPorcentaje { get; set; } // null si el mes anterior fue 0
    public int DiasConCobros { get; set; }
    public decimal? PromedioPorDia { get; set; }      // por día con cobros; null si no hubo
    public List<IngresoMesDto> Serie { get; set; } = new();   // 12 meses, con ceros
    public List<IngresoMetodoDto> PorMetodo { get; set; } = new();
    public List<IngresoSedeDto> PorSede { get; set; } = new();
    public List<IngresoDiaDto> PorDia { get; set; } = new();

    // "Mes siguiente": cifras a hoy; solo vienen cuando MesEnCurso
    public int? CitasAgendadasMesSiguiente { get; set; }
    public decimal? SaldoPorCobrar { get; set; }
}

// ───────── 2. Qué le queda a la clínica ─────────
public sealed class ClinicaDoctorFilaDto
{
    public string Tipo { get; set; } = "DOCTOR";      // DOCTOR | SIN_DOCTOR | SIN_TRATAMIENTO
    public int? OdontologoId { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Cobrado { get; set; }
    public decimal HonorarioLiquido { get; set; }
    public decimal Clinica { get; set; }
    public decimal IvaRetenido { get; set; }          // informativo: ya está dentro de Clinica
}

public sealed class ClinicaDoctorMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public List<ClinicaDoctorFilaDto> Filas { get; set; } = new();
    public decimal TotalCobrado { get; set; }
    public decimal TotalDoctores { get; set; }
    public decimal TotalClinica { get; set; }
    public decimal TotalAjustes { get; set; }
    public decimal TotalIvaRetenido { get; set; }
    public decimal CobradoSinSede { get; set; }       // Honorarios no ve los pagos sin sede
    public int PagosSinSede { get; set; }
    public int DiasCalculados { get; set; }
}

// ───────── 3. Por cobrar ─────────
public sealed class PorCobrarFilaDto
{
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string? Telefono { get; set; }
    public decimal Facturado { get; set; }
    public decimal Pagado { get; set; }
    public decimal Saldo { get; set; }
    public DateTime? UltimoPago { get; set; }         // hora de Guatemala
    public int DiasSinAbonar { get; set; }
}

public sealed class PorCobrarTramoDto
{
    public string Tramo { get; set; } = "";
    public int Pacientes { get; set; }
    public decimal Saldo { get; set; }
}

public sealed class PorCobrarDto
{
    public decimal TotalSaldo { get; set; }
    public int Pacientes { get; set; }
    public List<PorCobrarTramoDto> Tramos { get; set; } = new();
    public List<PorCobrarFilaDto> Filas { get; set; } = new();
}

// ───────── 4. Presupuestos ─────────
public sealed class PresupuestoEstadoDto
{
    public int EstatusPlanId { get; set; }
    public string Estatus { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal Total { get; set; }
    public decimal Cobrado { get; set; }
}

public sealed class AprobadoSinAbonoDto
{
    public int? OdontologoId { get; set; }
    public string Odontologo { get; set; } = "";
    public int Lineas { get; set; }
    public decimal Monto { get; set; }
}

public sealed class PresupuestosMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public List<PresupuestoEstadoDto> PorEstado { get; set; } = new();
    public int TotalCantidad { get; set; }
    public decimal TotalMonto { get; set; }
    public decimal TotalCobrado { get; set; }
    public decimal? AceptacionPorcentaje { get; set; }   // null sin presupuestos decididos
    public List<AprobadoSinAbonoDto> AprobadoSinAbonos { get; set; } = new();
    public decimal TotalAprobadoSinAbonos { get; set; }
}
