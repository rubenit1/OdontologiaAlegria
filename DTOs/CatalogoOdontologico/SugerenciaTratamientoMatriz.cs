namespace DTOs.CatalogoOdontologico;

public sealed class SugerenciaTratamientoMatriz
{
    public int Id { get; set; }
    public int TratamientoCatalogoId { get; set; }

    // Condiciones del diente (NULL = No aplica)
    public int? VitalidadDentalId { get; set; }
    public int? NivelCariesId { get; set; }

    // Condiciones binarias (NULL = No aplica, 1 = Debe cumplirse)
    public bool? RequiereRestoRadicular { get; set; }
    public bool? RequiereFractura { get; set; }
    public bool? RequiereAusente { get; set; }
    public bool? RequiereRetenido { get; set; }
    public bool? RequiereInfeccionPeriapical { get; set; }
    public bool? RequiereInfeccionPeriodontal { get; set; }

    // Control de sugerencia
    public bool EsObligatorio { get; set; }
    public int OrdenPrioridad { get; set; }
    public string? DescripcionRegla { get; set; }
    public bool Estado { get; set; }
}