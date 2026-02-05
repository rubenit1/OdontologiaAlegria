namespace DTOs.Radiografia;

/// <summary>
/// DTO para respuesta del API (incluye URL temporal de Azure Blob)
/// </summary>
public sealed class RadiografiaDto
{
    public int Id { get; set; }

    public int ExploracionId { get; set; }

    public string Categoria { get; set; } = string.Empty;

    public string? BlobName { get; set; }

    public string? ArchivoUrl { get; set; } // URL temporal con SAS token (válida 1 hora)

    public string? Observaciones { get; set; }

    public string? DientesIncluidos { get; set; }

    public DateTime Fecha { get; set; }

    public bool Estado { get; set; }
}