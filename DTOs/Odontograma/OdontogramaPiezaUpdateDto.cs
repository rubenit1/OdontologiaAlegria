namespace DTOs.Odontograma;

public sealed class DiagnosticoDetalleDto
{
    public int HallazgoId { get; set; }
    public int? SuperficieId { get; set; } // Opcional
}

public sealed class OdontogramaPiezaUpdateDto
{
    public int ExploracionId { get; set; }
    public int PiezaDentalId { get; set; }
    public string? Observaciones { get; set; }

    // Nuevo modelo: Especificar qué hallazgo va en qué superficie
    public List<DiagnosticoDetalleDto> DiagnosticosDetalle { get; set; } = new();

    public List<TratamientoSugeridoCreateDto> TratamientosSugeridos { get; set; } = new();
}

public sealed class TratamientoSugeridoCreateDto
{
    public int TratamientoCatalogoId { get; set; }
    public int Prioridad { get; set; }
    public string? Notas { get; set; }
}
