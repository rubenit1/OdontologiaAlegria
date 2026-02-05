namespace DTOs.Radiografia;

/// <summary>
/// DTO para actualizar metadatos de radiografía (NO el archivo)
/// </summary>
public sealed class RadiografiaUpdateDto
{
    public string? Categoria { get; set; } // "Maxilar" o "Mandibula"

    public string? Observaciones { get; set; }

    public string? DientesIncluidos { get; set; }
}