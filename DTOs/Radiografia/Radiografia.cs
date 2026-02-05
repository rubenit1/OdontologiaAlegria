namespace DTOs.Radiografia;

/// <summary>
/// Modelo base de Radiografía (mapeo directo de BD)
/// Este es opcional - solo si lo necesitas para algo específico
/// </summary>
public sealed class Radiografia
{
    public int Id { get; set; }

    public int ExploracionId { get; set; }

    public string Categoria { get; set; } = string.Empty;

    public string? BlobName { get; set; }

    public string? Observaciones { get; set; }

    public string? DientesIncluidos { get; set; }

    public DateTime Fecha { get; set; }

    public int? CreadoPorUsuarioId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public bool Estado { get; set; }
}