namespace DTOs.Recepcion;

public class PreferenciaResumenDto
{
    public int PacienteId { get; set; }
    public string Nombre { get; set; } = "";
    public string? Tipo { get; set; }
    public string? Nota { get; set; }
}

public class RecepcionCitaDto
{
    public int CitaId { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string? Telefono { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public string SedeNombre { get; set; } = "";
    public int EstadoId { get; set; }
    public string EstadoNombre { get; set; } = "";
    public string? MotivoNombre { get; set; }
    public string? NotaRecepcion { get; set; }
    public List<PreferenciaResumenDto> Preferencias { get; set; } = new();
}

public class ActualizarNotaRecepcionDto
{
    public string? NotaRecepcion { get; set; }
}
