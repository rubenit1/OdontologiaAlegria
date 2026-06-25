namespace DTOs.Consultorio;
public sealed class ConsultorioCreateDto
{
    public int SedeId { get; set; }
    public string Nombre { get; set; } = default!;
    public bool? Estado { get; set; }             // opcional; SP usa 1 por defecto
}
