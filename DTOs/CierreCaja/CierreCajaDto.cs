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

// Resumen calculado del día (preview antes de cerrar)
public class ResumenDiaDto
{
    public DateTime Fecha { get; set; }
    public bool YaCerrado { get; set; }
    public decimal TotalGeneral { get; set; }
    public int CantidadPagos { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public List<DesgloseMetodoDto> Desglose { get; set; } = new();
    public List<PagoDelDiaDto> Pagos { get; set; } = new();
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
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public string? Observaciones { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public DateTime FechaCierre { get; set; }
    public List<DesgloseMetodoDto> Desglose { get; set; } = new();
}
