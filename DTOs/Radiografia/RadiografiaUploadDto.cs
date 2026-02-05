namespace DTOs.Radiografia;

/// <summary>
/// DTO para subir radiografía con archivo desde el frontend
/// </summary>
public sealed class RadiografiaUploadDto
{
    public int ExploracionId { get; set; }

    public string Categoria { get; set; } = string.Empty; // "Maxilar" o "Mandibula"

    public IFormFile Archivo { get; set; } = null!; // El archivo de imagen

    public string? Observaciones { get; set; }

    public string? DientesIncluidos { get; set; }
}