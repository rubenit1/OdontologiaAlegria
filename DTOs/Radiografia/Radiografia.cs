namespace DTOs.Radiografia;

public sealed class Radiografia
{
    public int Id { get; set; }
    public int ExploracionId { get; set; }
    public int TipoRadiografiaId { get; set; }
    public string? DientesIncluidos { get; set; }
    public string? ArchivoUrl { get; set; }
    public DateTime Fecha { get; set; }
    public bool Estado { get; set; }
}