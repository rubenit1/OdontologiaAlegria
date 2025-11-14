namespace DTOs.Radiografia;

public sealed class RadiografiaCreateDto
{
    public int ExploracionId { get; set; }
    public int TipoRadiografiaId { get; set; }
    public string? DientesIncluidos { get; set; }
    public string? ArchivoUrl { get; set; }
}