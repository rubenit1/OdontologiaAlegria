namespace DTOs.Receta;

public class RecetaDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string? PacienteEmail { get; set; }
    public string? PacienteTelefono { get; set; }
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public string? OdontologoMatricula { get; set; }
    public int? CitaId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Diagnostico { get; set; }
    public string? IndicacionesGenerales { get; set; }
    public string Estado { get; set; } = "ACTIVA";
    public string? CodigoVerificacion { get; set; }

    // P11a: auditoría. Solo la ven doctores y administradores (el controller la oculta al resto).
    // NULL en recetas anteriores a V7.
    public string? EmitidaPorUsuario { get; set; }
    public string? AnuladaPorUsuario { get; set; }
    public DateTime? FechaAnulacion { get; set; }   // hora de Guatemala
    public string? MotivoAnulacion { get; set; }
    public List<RecetaItemDto> Items { get; set; } = new();
}

public class RecetaItemDto
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int? MedicamentoId { get; set; }
    public string NombreMedicamento { get; set; } = "";
    public string Dosis { get; set; } = "";
    public string Frecuencia { get; set; } = "";
    public string Duracion { get; set; } = "";
    public string? Instrucciones { get; set; }
    public int Orden { get; set; }
}
