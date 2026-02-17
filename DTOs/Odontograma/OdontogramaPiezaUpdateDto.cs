using DTOs.Odontograma;

namespace DTOs.Odontograma;

public sealed class OdontogramaPiezaUpdateDto
{
    public int ExploracionId { get; set; }
    public int PiezaDentalId { get; set; }
    public string? Observaciones { get; set; }

    // Listas de IDs para el catálogo general
    public List<int> HallazgosIds { get; set; } = new();
    
    // Lista de superficies (IDs)
    public List<int> SuperficiesAfectadas { get; set; } = new();

    // Tratamientos sugeridos
    public List<TratamientoSugeridoCreateDto> TratamientosSugeridos { get; set; } = new();
}
