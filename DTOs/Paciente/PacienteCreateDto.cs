using System.ComponentModel.DataAnnotations;

namespace DTOs.Paciente;
public sealed class PacienteCreateDto
{
    public string Nombre { get; set; } = default!;
    public string? SegundoNombre { get; set; }
    public string Apellido { get; set; } = default!;
    public string? SegundoApellido { get; set; }
    public DateOnly? FechaNacimiento { get; set; }   // opcional (pacientes antiguos sin registro)
    public string? Dpi { get; set; }                 // opcional (menores de edad sin DPI)
    public string? Nit { get; set; }
    public string Direccion { get; set; }
    public string Email { get; set; }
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
}