namespace DTOs.CatalogoOdontologico;

public sealed class ObtenerSugerenciasRequestDto
{
    public int? VitalidadDentalId { get; set; }
    public int? NivelCariesId { get; set; }
    public bool EsRestoRadicular { get; set; }
    public bool TieneFractura { get; set; }
    public bool EstaAusente { get; set; }
    public bool EstaRetenido { get; set; }
    public bool TieneInfeccionPeriapical { get; set; }
    public bool TieneInfeccionPeriodontal { get; set; }
}