namespace DTOs.Odontograma;

public sealed class OdontogramaDetalleDto
{
    public int Id { get; set; }
    public int ExploracionId { get; set; }
    public int PiezaDentalId { get; set; }
    public string CodigoFdi { get; set; } = string.Empty;
    public string PiezaDentalNombre { get; set; } = string.Empty;

    public int? VitalidadDentalId { get; set; }
    public string? VitalidadNombre { get; set; }

    public bool TieneCaries { get; set; }
    public int? NivelCariesId { get; set; }
    public string? NivelCariesNombre { get; set; }

    public bool EsRestoRadicular { get; set; }
    public bool TieneFractura { get; set; }
    public bool EstaAusente { get; set; }
    public bool EstaRetenido { get; set; }

    public int NivelDolor { get; set; }
    public int NivelMovilidad { get; set; }

    public string? Observaciones { get; set; }

    // Listas relacionadas
    public List<SuperficieDto> SuperficiesAfectadas { get; set; } = new();
    public List<InfeccionDto> Infecciones { get; set; } = new();
    public List<TratamientoSugeridoDto> TratamientosSugeridos { get; set; } = new();
}

// DTOs auxiliares para las relaciones
public sealed class SuperficieDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public sealed class InfeccionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public sealed class TratamientoSugeridoDto
{
    public int Id { get; set; }
    public int TratamientoCatalogoId { get; set; }
    public string TratamientoNombre { get; set; } = string.Empty;
    public string? TratamientoDescripcion { get; set; }
    public int Prioridad { get; set; }
    public string? Notas { get; set; }
}