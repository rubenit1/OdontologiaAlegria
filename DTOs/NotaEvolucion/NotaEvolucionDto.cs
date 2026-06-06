namespace DTOs.NotaEvolucion;

public class NotaEvolucionDto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public DateTime FechaCita { get; set; }
    public string? Subjetivo { get; set; }
    public string? Objetivo { get; set; }
    public string? Evaluacion { get; set; }
    public string? Plan { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class NotaEvolucionCreateDto
{
    public int CitaId { get; set; }
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public string? Subjetivo { get; set; }
    public string? Objetivo { get; set; }
    public string? Evaluacion { get; set; }
    public string? Plan { get; set; }
}
