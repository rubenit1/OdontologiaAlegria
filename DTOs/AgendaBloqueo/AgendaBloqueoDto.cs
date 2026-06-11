namespace DTOs.AgendaBloqueo;

public class AgendaBloqueoDto
{
    public int Id { get; set; }
    public int? OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public int? SedeId { get; set; }
    public string SedeNombre { get; set; } = "";
    public int? ConsultorioId { get; set; }
    public string ConsultorioNombre { get; set; } = "";
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string Motivo { get; set; } = "";
    public bool EstadoActivo { get; set; }
}

public class CrearBloqueoDto
{
    public int? OdontologoId { get; set; }
    public int? SedeId { get; set; }
    public int? ConsultorioId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string? Motivo { get; set; }
}
