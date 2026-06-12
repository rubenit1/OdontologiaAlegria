namespace DTOs.Paciente;

// Resultado de la detección de posibles duplicados al registrar un paciente.
public sealed class PacienteSimilarDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Dpi { get; set; }
    public int? Telefono { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string Motivo { get; set; } = string.Empty; // por qué coincide: DPI / Teléfono / Nombre
}
