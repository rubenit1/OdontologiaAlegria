namespace DTOs.Odontograma;

public sealed class Odontograma
{
    public int Id { get; set; }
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
    public DateTime FechaCreacion { get; set; }
    public bool Estado { get; set; }
}