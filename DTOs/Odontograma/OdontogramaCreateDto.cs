namespace DTOs.Odontograma;

public sealed class OdontogramaCreateDto
{
    //  MANTENER SOLO ESTOS
    public int PiezaDentalId { get; set; }
    public int? VitalidadDentalId { get; set; }

    public bool TieneCaries { get; set; }
    public int? NivelCariesId { get; set; }

    public bool EsRestoRadicular { get; set; }
    public bool TieneFractura { get; set; }
    public bool EstaAusente { get; set; }
    public bool EstaRetenido { get; set; }
    public bool EstaImpactado { get; set; }
    public bool EsAvulsion { get; set; }
    public bool EsSupernumerario { get; set; }

    public int NivelDolor { get; set; }
    public bool TieneDolorPresion { get; set; }
    public bool TieneSensibilidadTemperatura { get; set; }

    public int NivelMovilidad { get; set; }

    public bool TieneCambioColor { get; set; }
    public bool TieneDesgaste { get; set; }
    public bool TieneDesmineralizacion { get; set; }
    public bool TieneQuiste { get; set; }

    public bool TieneRestauracionDeficiente { get; set; }
    public bool TieneRestauracionFuncional { get; set; }

    public bool EndodonciaFuncional { get; set; }
    public bool EndodonciaInfuncional { get; set; }

    public bool TieneImplante { get; set; }

    public string? Observaciones { get; set; }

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