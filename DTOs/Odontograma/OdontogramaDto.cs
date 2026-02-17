namespace DTOs.Odontograma;

public sealed class OdontogramaDto
{
    public int Id { get; set; }
    public int ExploracionId { get; set; }
    public int PiezaDentalId { get; set; }
    public string CodigoFdi { get; set; } = string.Empty;
    public string PiezaDentalNombre { get; set; } = string.Empty;

    public int NivelDolor { get; set; }
    public string? Observaciones { get; set; }
    public bool Estado { get; set; }
    
    // Los hallazgos, superficies e infecciones ahora se manejan como listas separadas 
    // en el resultado de la exploración completa.
}