namespace DTOs.Presupuesto;

public sealed class DetalleUpdateDto
{
    public int? Cantidad { get; set; }
    public decimal? DescuentoPorcentaje { get; set; }
    public decimal? DescuentoMonto { get; set; }
    public int? EstatusDetalleId { get; set; }
    public int? UsuarioAutorizoId { get; set; }
    public int? MedicoAsignadoId { get; set; }

    public int UsuarioId { get; set; } 

}