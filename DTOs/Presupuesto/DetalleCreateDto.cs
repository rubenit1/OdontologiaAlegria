namespace DTOs.Presupuesto;

public sealed class DetalleCreateDto
{
    public int PlanTratamientoId { get; set; }
    public int TratamientoCatalogoId { get; set; }
    public int NivelPrecioSeleccionado { get; set; } = 1;
    public int Cantidad { get; set; } = 1;

    public decimal? DescuentoPorcentaje { get; set; }
    public decimal? DescuentoMonto { get; set; }
    public string? MotivoDescuento { get; set; }
    public int? UsuarioAutorizoId { get; set; }
    public int? MedicoAsignadoId { get; set; }

    public int UsuarioId { get; set; }
}