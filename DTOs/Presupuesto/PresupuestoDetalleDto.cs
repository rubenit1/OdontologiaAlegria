namespace DTOs.Presupuesto;

public sealed class PresupuestoDetalleDto
{
    public int Id { get; set; }
    public int PlanTratamientoId { get; set; }
    public string TratamientoNombre { get; set; } = string.Empty;
    public decimal PrecioUnitarioBase { get; set; }
    public int Cantidad { get; set; }
    public decimal SubtotalFinal { get; set; }
    public string EstatusNombre { get; set; } = string.Empty;

    // Info Descuentos
    public decimal DescuentoPorcentaje { get; set; }
    public decimal DescuentoMonto { get; set; }
    public string? MotivoDescuento { get; set; }
}