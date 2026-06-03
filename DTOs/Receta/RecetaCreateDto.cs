namespace DTOs.Receta;

public class RecetaCreateDto
{
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public int? CitaId { get; set; }
    public string? Diagnostico { get; set; }
    public string? IndicacionesGenerales { get; set; }
    public List<RecetaItemCreateDto> Items { get; set; } = new();
}

public class RecetaItemCreateDto
{
    public int? MedicamentoId { get; set; }
    public string NombreMedicamento { get; set; } = "";
    public string Dosis { get; set; } = "";
    public string Frecuencia { get; set; } = "";
    public string Duracion { get; set; } = "";
    public string? Instrucciones { get; set; }
    public int Orden { get; set; } = 1;
}
