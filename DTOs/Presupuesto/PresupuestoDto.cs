namespace DTOs.Presupuesto;

public sealed class PresupuestoDto
{
    public int Id { get; set; }
    public string NombrePlan { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaCierre { get; set; }

    // Totales
    public decimal TotalBruto { get; set; }
    public decimal TotalDescuento { get; set; }
    public decimal TotalFinal { get; set; }

    // Relaciones
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string EstatusNombre { get; set; } = string.Empty;
    public string UsuarioCreadorNombre { get; set; } = string.Empty;
}