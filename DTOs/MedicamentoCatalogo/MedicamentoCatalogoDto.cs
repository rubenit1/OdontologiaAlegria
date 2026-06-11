namespace DTOs.MedicamentoCatalogo;
public sealed class MedicamentoCatalogoDto
{
    public int Id { get; set; }
    public string? Nombre_Generico { get; set; }
    public string? Nombre_Comercial { get; set; }
    public bool Estado { get; set; }
    public int? GrupoId { get; set; }
    public string? GrupoNombre { get; set; }
    public string? DosisJson { get; set; }
    public string? FrecuenciaJson { get; set; }
    public int? DiasMaximos { get; set; }
    public string? AdvertenciaAuto { get; set; }
    public string? InstruccionAuto { get; set; }
    public bool RequiereAcompanante { get; set; }
    public bool EsAnsiolisisLigera { get; set; }
}