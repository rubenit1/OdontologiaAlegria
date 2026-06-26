using System.ComponentModel.DataAnnotations;

namespace DTOs.Liquidacion;

// Tratamiento con su regla de comisión (para el dropdown de la pantalla)
public sealed class TratamientoComisionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public decimal? BaseHonorario { get; set; }
    public string TipoComision { get; set; } = "PORCENTAJE";   // PORCENTAJE | MONTO_FIJO
    public decimal? MontoDoctor { get; set; }
    public decimal? MontoClinica { get; set; }
}

// Config de liquidación por doctor (response)
public sealed class OdontologoLiquidacionDto
{
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;
    public int? ConfigId { get; set; }
    public string Modelo { get; set; } = "ESTANDAR";           // ESTANDAR | DIRECTO | REFERENTE
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public string? ReferenteNombre { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

// Config (request)
public sealed class OdontologoLiquidacionSaveDto
{
    [Required] public int OdontologoId { get; set; }
    [Required] public string Modelo { get; set; } = "ESTANDAR";
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

// Fila de liquidación (response)
public sealed class LiquidacionDetalleDto
{
    public int Id { get; set; }
    public int LiquidacionId { get; set; }
    public int OdontologoId { get; set; }
    public string? OdontologoNombre { get; set; }
    public int? PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public int? TratamientoId { get; set; }
    public string? TratamientoDesc { get; set; }
    public decimal Valor { get; set; }
    public decimal Abono { get; set; }
    public decimal Saldo { get; set; }
    public int? MetodoPagoId { get; set; }
    public string? MetodoPago { get; set; }
    public bool RequiereFactura { get; set; }
    public decimal? MontoFactura { get; set; }
    public decimal BaseHonorario { get; set; }
    public decimal MontoDoctor { get; set; }
    public decimal MontoClinica { get; set; }
    public decimal? ComisionReferente { get; set; }
    public bool EsManual { get; set; }
    public int? PlanDetalleId { get; set; }
    public int? PagoId { get; set; }
}

// Fila (request crear/editar). Los montos se calculan en el servidor.
public sealed class LiquidacionDetalleSaveDto
{
    [Required] public int LiquidacionId { get; set; }
    [Required] public int OdontologoId { get; set; }
    public int? PacienteId { get; set; }
    [Required] public string PacienteNombre { get; set; } = string.Empty;
    public int? TratamientoId { get; set; }
    public string? TratamientoDesc { get; set; }
    public decimal Valor { get; set; }
    public decimal Abono { get; set; }
    public int? MetodoPagoId { get; set; }
    public bool RequiereFactura { get; set; }
    public decimal? BaseHonorarioOverride { get; set; }
    public decimal? MontoDoctorOverride { get; set; }
    public decimal? MontoClinicaOverride { get; set; }
    public bool EsManual { get; set; }
    // Integración con presupuesto: si viene, se cobra contra esta línea del plan
    public int? PlanDetalleId { get; set; }
    public int? PlanTratamientoId { get; set; }
}

// Línea cobrable del presupuesto del paciente
public sealed class PendienteDto
{
    public int PlanDetalleId { get; set; }
    public int PlanTratamientoId { get; set; }
    public int? TratamientoId { get; set; }
    public string TratamientoNombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int? OdontologoId { get; set; }
    public string? OdontologoNombre { get; set; }
    public string? Estatus { get; set; }
}

// Cabecera (response)
public sealed class LiquidacionDto
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string? SedeNombre { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "ABIERTA";
    public decimal TotalGeneral { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal? EfectivoContado { get; set; }
    public decimal? Diferencia { get; set; }
    public string? Observaciones { get; set; }
    public DateTime? FechaCierre { get; set; }
    public List<LiquidacionDetalleDto> Detalles { get; set; } = new();
}

public sealed class AbrirLiquidacionDto
{
    [Required] public int SedeId { get; set; }
    [Required] public DateTime Fecha { get; set; }
}

public sealed class CerrarLiquidacionDto
{
    [Range(0, 99999999)] public decimal EfectivoContado { get; set; }
    public string? Observaciones { get; set; }
}

// Fila sugerida desde citas del día
public sealed class PrecargaFilaDto
{
    public int? CitaId { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;
}

public sealed class PrecargaDto
{
    public List<PrecargaFilaDto> Filas { get; set; } = new();
    public List<OdontologoLiquidacionDto> Config { get; set; } = new();
    public List<TratamientoComisionDto> Tratamientos { get; set; } = new();
}
