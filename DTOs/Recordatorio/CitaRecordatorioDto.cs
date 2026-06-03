namespace DTOs.Recordatorio;

public class CitaRecordatorioDto
{
    public int Id { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string PacienteEmail { get; set; } = "";
    public string? PacienteTelefono { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public string SedeNombre { get; set; } = "";
}
