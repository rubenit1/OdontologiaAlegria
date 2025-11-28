namespace DTOs.Presupuesto;

public sealed class PresupuestoCreateDto
{
    public int PacienteId { get; set; }
    public int UsuarioCreadorId { get; set; }
    public string? NombrePlan { get; set; }
    public string? Observaciones { get; set; }
}