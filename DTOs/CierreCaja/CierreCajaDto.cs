using System.ComponentModel.DataAnnotations;

namespace DTOs.CierreCaja;

public class DesgloseMetodoDto
{
    public int MetodoPagoId { get; set; }
    public string MetodoPago { get; set; } = "";
    public decimal Total { get; set; }
    public int Cantidad { get; set; }
}

public class PagoDelDiaDto
{
    public int PagoId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string MetodoPago { get; set; } = "";
    public decimal Monto { get; set; }
    public DateTime? FechaPago { get; set; }
    public string? ReferenciaExterna { get; set; }
}

// Lo que salió de caja para un doctor (su líquido del día, todas las sedes)
public class SalidaDoctorDto
{
    public int? OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public decimal Monto { get; set; }
}

// Resumen calculado del día (preview antes de cerrar)
public class ResumenDiaDto
{
    public DateTime Fecha { get; set; }
    public bool YaCerrado { get; set; }
    public decimal TotalGeneral { get; set; }
    public int CantidadPagos { get; set; }
    public decimal EfectivoRecibido { get; set; }
    public decimal PagadoDoctores { get; set; }
    public decimal PagadoAjustes { get; set; }
    // efectivo recibido − pagado a doctores − ajustes pagados (laboratorio, envíos)
    public decimal EfectivoEsperado { get; set; }
    public List<SalidaDoctorDto> SalidasDoctores { get; set; } = new();
    public List<DesgloseMetodoDto> Desglose { get; set; } = new();
    public List<PagoDelDiaDto> Pagos { get; set; } = new();

    // --- Lo que guardó el cierre de ese día (null si el día no está cerrado) ---
    public int? CierreId { get; set; }
    public decimal? CierreTotalGeneral { get; set; }
    public int? CierreCantidadPagos { get; set; }
    public decimal? CierreEfectivoEsperado { get; set; }
    public decimal? CierreEfectivoContado { get; set; }
    public decimal? CierreDiferencia { get; set; }
    // El día está cerrado y el total o la cantidad de pagos confirmados ya no
    // coincide con lo guardado. El efectivo esperado NO dispara el aviso: puede
    // moverse sin que cambie la caja (porcentaje del doctor, ajustes, reparto).
    public bool CambioTrasCierre { get; set; }
    // Cierre anterior a V5: su efectivo esperado se calculó con la fórmula vieja
    public bool CierreAnteriorAV5 { get; set; }
    public bool PuedeVolverACerrar { get; set; }
}

public class RegistrarCierreDto
{
    [Required]
    public DateTime Fecha { get; set; }

    [Range(0, 9999999)]
    public decimal EfectivoContado { get; set; }

    public string? Observaciones { get; set; }
}

public class CierreCajaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal TotalGeneral { get; set; }
    public int CantidadPagos { get; set; }
    public decimal? EfectivoRecibido { get; set; }   // NULL en cierres anteriores a V5
    public decimal? PagadoDoctores { get; set; }
    public decimal? PagadoAjustes { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public string? Observaciones { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public DateTime FechaCierre { get; set; }
    // Misma regla que ResumenDiaDto.CambioTrasCierre: total o cantidad de pagos
    public bool Desactualizado { get; set; }
    public bool AnteriorAV5 { get; set; }
    // Filas en CierreCajaHistorial: cuántas veces se volvió a cerrar ese día
    public int VecesReemplazado { get; set; }
    public List<DesgloseMetodoDto> Desglose { get; set; } = new();
}

// Volver a cerrar un día cuya caja cambió después del cierre
public class VolverACerrarDto
{
    // decimal? + Required: con decimal, un cuerpo sin el campo guardaría Q0.00
    [Required(ErrorMessage = "ingresa el efectivo contado")]
    [Range(0, 9999999, ErrorMessage = "el efectivo contado no es válido")]
    public decimal? EfectivoContado { get; set; }

    // Obligatorio (se valida en el controller para responder { mensaje })
    public string? Motivo { get; set; }
}

// Un cierre que fue reemplazado al volver a cerrar (fechas en hora de Guatemala)
public class CierreCajaHistorialDto
{
    public int Id { get; set; }
    public int CierreId { get; set; }
    public decimal TotalGeneral { get; set; }
    public int CantidadPagos { get; set; }
    public decimal? EfectivoRecibido { get; set; }
    public decimal? PagadoDoctores { get; set; }
    public decimal? PagadoAjustes { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public string? Observaciones { get; set; }
    public string UsuarioNombre { get; set; } = "";          // quién hizo ese cierre
    public DateTime FechaCierre { get; set; }
    public string ReemplazadoPorNombre { get; set; } = "";   // quién volvió a cerrar
    public DateTime FechaReemplazo { get; set; }
    public string Motivo { get; set; } = "";
    public List<DesgloseMetodoDto> Desglose { get; set; } = new();
}
