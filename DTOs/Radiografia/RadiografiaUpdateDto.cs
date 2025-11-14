namespace DTOs.Radiografia;

public sealed class RadiografiaUpdateDto
{
    public int? TipoRadiografiaId { get; set; }
    public string? DientesIncluidos { get; set; }
    public string? ArchivoUrl { get; set; }
}