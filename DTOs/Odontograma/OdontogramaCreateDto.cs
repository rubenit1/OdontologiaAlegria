namespace DTOs.Odontograma;

public sealed class OdontogramaCreateDto
{
    public int ExploracionId { get; set; }
    public int PiezaDentalId { get; set; }
    public int? VitalidadDentalId { get; set; }

    public bool TieneCaries { get; set; }
    public int? NivelCariesId { get; set; }

    public bool EsRestoRadicular { get; set; }
    public bool TieneFractura { get; set; }
    public bool EstaAusente { get; set; }
    public bool EstaRetenido { get; set; }

    public int NivelDolor { get; set; }
    public int NivelMovilidad { get; set; }

    public string? Observaciones { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    // Relaciones N:N
    public List<int> SuperficiesAfectadas { get; set; } = new();
    public List<int> Infecciones { get; set; } = new();
    public List<TratamientoSugeridoCreateDto> TratamientosSugeridos { get; set; } = new();
}

public sealed class TratamientoSugeridoCreateDto
{
    public int TratamientoCatalogoId { get; set; }
    public int Prioridad { get; set; }
    public string? Notas { get; set; }
}