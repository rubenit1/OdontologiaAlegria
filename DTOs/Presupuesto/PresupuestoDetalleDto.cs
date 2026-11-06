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

    // Odontólogo tratante de la línea (usuario.id). Base del reporte de honorarios.
    public int? MedicoAsignadoId { get; set; }
    public string? MedicoAsignadoNombre { get; set; }

    // Abonado a esta línea (pagos confirmados). Saldo = SubtotalFinal − MontoPagado.
    public decimal MontoPagado { get; set; }

    // Info Descuentos
    public decimal DescuentoPorcentaje { get; set; }
    public decimal DescuentoMonto { get; set; }
    public string? MotivoDescuento { get; set; }
}