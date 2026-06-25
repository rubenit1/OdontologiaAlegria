namespace DTOs.Consultorio;
public sealed class ConsultorioDto
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string? Nombre { get; set; }
    public bool Estado { get; set; }
}
