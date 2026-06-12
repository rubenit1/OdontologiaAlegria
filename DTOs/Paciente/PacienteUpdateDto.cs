public sealed class PacienteUpdateDto
{
    public string Nombre { get; set; }
    public string? SegundoNombre { get; set; }
    public string Apellido { get; set; }
    public string? SegundoApellido { get; set; }
    public DateOnly? FechaNacimiento { get; set; }   // opcional
    public string? Dpi { get; set; }                 // opcional
    public string? Nit { get; set; }
    public string? Direccion { get; set; }           // opcional
    public string? Email { get; set; }
    public int Telefono { get; set; }
    public string? TelefonoSecundario { get; set; }
    public string? TelefonoTerciario { get; set; }
    public bool Estado { get; set; }
    public string? Instagram { get; set; }
    public string? Tiktok { get; set; }
    public string? Facebook { get; set; }

    // llaves foraneas

    public int GeneroId { get; set; }
    public int? EstadoCivilId { get; set; }   // opcional
    public int? TipoSangreId { get; set; }    // opcional
    public int? OrigenId { get; set; }        // opcional
    public int? ReferidoPorPacienteId { get; set; }
    public int SedeId { get; set; }
    public bool TieneHijos { get; set; }

    // Menor de edad / responsable (tutor)
    public bool EsMenor { get; set; }
    public int? ResponsablePacienteId { get; set; }
    public string? ResponsableNombre { get; set; }
    public string? ResponsableDpi { get; set; }
    public string? ResponsableTelefono { get; set; }
    public string? ResponsableParentesco { get; set; }
}