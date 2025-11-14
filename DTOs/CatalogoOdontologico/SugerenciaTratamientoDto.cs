namespace DTOs.CatalogoOdontologico;

public sealed class SugerenciaTratamientoDto
{
    public int TratamientoId { get; set; }
    public string TratamientoNombre { get; set; } = string.Empty;
    public string? TratamientoDescripcion { get; set; }
    public bool EsObligatorio { get; set; }
    public int OrdenPrioridad { get; set; }
    public string? DescripcionRegla { get; set; }
    public string TipoSugerencia { get; set; } = string.Empty; // "REQUERIDO" o "SUGERIDO"
}