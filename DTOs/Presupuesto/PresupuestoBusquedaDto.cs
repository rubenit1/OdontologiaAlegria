namespace DTOs.Presupuesto;

public sealed class PresupuestoBusquedaDto
{
    public int Id { get; set; }
    public string NombrePlan { get; set; } = string.Empty;
    public string PacienteNombre { get; set; } = string.Empty;
    public string EstatusNombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public decimal TotalFinal { get; set; }
}