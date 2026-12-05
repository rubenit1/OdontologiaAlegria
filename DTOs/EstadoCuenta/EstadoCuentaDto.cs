using System.ComponentModel.DataAnnotations;

namespace DTOs.EstadoCuenta;

public class PlanCuentaDto
{
    public int PlanId { get; set; }
    public string NombrePlan { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
    public string Estatus { get; set; } = "";
    public decimal TotalFinal { get; set; }
    public decimal Pagado { get; set; }
    public decimal Saldo => TotalFinal - Pagado;
}

public class PagoCuentaDto
{
    public int PagoId { get; set; }
    public int? PlanId { get; set; }
    public string? NombrePlan { get; set; }
    public DateTime? FechaPago { get; set; }
    public decimal Monto { get; set; }
    public string MetodoPago { get; set; } = "";
    public string Estado { get; set; } = "";
    public string? ReferenciaExterna { get; set; }

    // P20 (S-026): quién registró el pago y, si se anuló, quién y cuándo (hora de Guatemala).
    // AnuladoPor null en un pago anulado = anulado antes de V11.
    public string? RegistradoPor { get; set; }
    public string? AnuladoPor { get; set; }
    public DateTime? FechaAnulacion { get; set; }
}

public class EstadoCuentaDto
{
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public decimal TotalFacturado { get; set; }
    public decimal TotalPagado { get; set; }
    public decimal SaldoPendiente => TotalFacturado - TotalPagado;
    public List<PlanCuentaDto> Planes { get; set; } = new();
    public List<PagoCuentaDto> Pagos { get; set; } = new();
}

public class RegistrarPagoDto
{
    [Required]
    public int PacienteId { get; set; }

    public int? PlanId { get; set; }

    // Línea del presupuesto que se está cobrando (para honorarios por doctor).
    // Compatibilidad: un solo tratamiento. Para varios, usar Aplicaciones.
    public int? PlanDetalleId { get; set; }

    // Reparto del abono entre varias líneas del presupuesto (ej. rellenos + limpieza).
    public List<AplicacionPagoDto>? Aplicaciones { get; set; }

    // Sede donde se cobra (para el reporte por sede y el cierre). Obligatoria:
    // un pago sin sede no aparece en Honorarios.
    [Required(ErrorMessage = "elige la sede"), Range(1, int.MaxValue, ErrorMessage = "elige la sede")]
    public int? SedeId { get; set; }

    [Required]
    public int MetodoPagoId { get; set; }

    [Range(0.01, 9999999)]
    public decimal Monto { get; set; }

    public string? ReferenciaExterna { get; set; }
}

public class AplicacionPagoDto
{
    [Required]
    public int PlanDetalleId { get; set; }

    [Range(0.01, 9999999)]
    public decimal Monto { get; set; }
}
