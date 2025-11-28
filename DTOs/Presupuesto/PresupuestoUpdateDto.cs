namespace DTOs.Presupuesto;

public sealed class PresupuestoUpdateDto
{
    public string? NombrePlan { get; set; }
    public string? Observaciones { get; set; }
    public int? EstatusPlanId { get; set; }
}