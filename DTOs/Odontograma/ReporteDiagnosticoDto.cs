namespace DTOs.Odontograma;

public sealed class ReporteDiagnosticoDto
{
    public string NumeroDiente { get; set; } = string.Empty;
    public string NombreDiente { get; set; } = string.Empty;
    public int Cuadrante { get; set; }
    public string TipoDenticion { get; set; } = string.Empty;

    public string Vitalidad { get; set; } = string.Empty;
    public string EstadoCaries { get; set; } = string.Empty;
    public string? SuperficiesAfectadas { get; set; }
    public string? Infecciones { get; set; }

    public string NivelDolor { get; set; } = string.Empty;
    public string NivelMovilidad { get; set; } = string.Empty;
    public string EstadoPresencia { get; set; } = string.Empty;

    public string? TratamientosSugeridos { get; set; }
    public string? Observaciones { get; set; }
    public string? LeyendaInterconsulta { get; set; }
}